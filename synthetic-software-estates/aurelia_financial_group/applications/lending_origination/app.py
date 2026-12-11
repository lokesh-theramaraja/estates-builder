from __future__ import annotations

from datetime import datetime, timezone
from decimal import Decimal
from enum import StrEnum
import os
from typing import Literal
from uuid import UUID

import httpx
from fastapi import FastAPI, Header, HTTPException, Query
from pydantic import BaseModel, ConfigDict, Field

from application_workflow import LoanWorkflow
from lending_domain import (
    ApplicationStatus,
    EmploymentStatus,
    LoanPurpose,
    FinancialSnapshot,
)
from product_catalog import LoanProductCatalog
from repayment_schedule import build_schedule
from underwriting import (
    DEFAULT_RULES,
    UnderwritingInput,
    assess_application,
)


def to_camel(value: str) -> str:
    first, *rest = value.split("_")
    return first + "".join(part.capitalize() for part in rest)


class LoanStatus(StrEnum):
    SUBMITTED = "SUBMITTED"
    DOCUMENTS_REQUIRED = "DOCUMENTS_REQUIRED"
    UNDER_REVIEW = "UNDER_REVIEW"
    OFFERED = "OFFERED"
    APPROVED = "APPROVED"
    DECLINED = "DECLINED"
    WITHDRAWN = "WITHDRAWN"
    EXPIRED = "EXPIRED"


class LoanRequest(BaseModel):
    model_config = ConfigDict(alias_generator=to_camel, populate_by_name=True, extra="forbid")

    customer_id: UUID
    requested_amount_minor: int = Field(
        ge=100_000,
        le=50_000_000,
        description="Integer amount in minor currency units",
    )
    currency: Literal["USD", "EUR", "GBP"]
    term_months: int = Field(ge=6, le=360)
    correlation_id: str = Field(pattern=r"^[A-Za-z0-9._:-]{8,80}$")
    purpose: LoanPurpose
    annual_income_minor: int = Field(ge=12, le=10_000_000_000)
    monthly_debt_minor: int = Field(ge=0, le=1_000_000_000, default=0)
    employment_status: EmploymentStatus
    consent_to_credit_check: Literal[True]


class LoanApplication(BaseModel):
    model_config = ConfigDict(alias_generator=to_camel, populate_by_name=True)

    loan_application_id: UUID
    customer_id: UUID
    purpose: LoanPurpose
    employment_status: EmploymentStatus
    requested_amount_minor: int
    currency: str
    term_months: int
    status: LoanStatus
    version: int
    submitted_at: datetime
    correlation_id: str
    underwriting_score: int | None = None
    reason_codes: tuple[str, ...] = ()


class LoanProductResponse(BaseModel):
    model_config = ConfigDict(alias_generator=to_camel, populate_by_name=True)

    product_code: str
    display_name: str
    purpose: LoanPurpose
    minimum_amount_minor: int
    maximum_amount_minor: int
    minimum_term_months: int
    maximum_term_months: int
    base_rate_percent: Decimal
    supported_currencies: tuple[str, ...]


class ReviewRequest(BaseModel):
    model_config = ConfigDict(alias_generator=to_camel, populate_by_name=True, extra="forbid")

    reviewer_id: str = Field(min_length=1, max_length=120)
    expected_version: int = Field(ge=1)
    score: int = Field(ge=0, le=100)
    reason_codes: tuple[str, ...] = Field(min_length=1, max_length=30)


class ScheduleRequest(BaseModel):
    model_config = ConfigDict(alias_generator=to_camel, populate_by_name=True, extra="forbid")

    annual_rate_percent: Decimal = Field(ge=0, le=100)
    first_due_date: datetime


class ScheduleResponse(BaseModel):
    model_config = ConfigDict(alias_generator=to_camel, populate_by_name=True)

    principal_minor: int
    currency: str
    annual_rate_percent: Decimal
    term_months: int
    scheduled_payment_minor: int
    total_interest_minor: int
    total_repayment_minor: int
    final_due_date: datetime
    installment_count: int


class LendingService:
    def __init__(self) -> None:
        self._workflow = LoanWorkflow()
        self._products = LoanProductCatalog()

    def submit(
        self,
        request: LoanRequest,
        customer_active: bool,
        risk_decision: str,
        idempotency_key: str | None = None,
    ) -> LoanApplication:
        if not customer_active:
            raise ValueError("Customer is not active")
        if risk_decision == "DECLINE":
            raise ValueError("Risk policy declined the application")
        if risk_decision not in {"APPROVE", "REVIEW"}:
            raise ValueError("Unsupported risk decision")
        application = self._workflow.create(
            customer_id=request.customer_id,
            purpose=request.purpose,
            employment_status=request.employment_status,
            annual_income_minor=request.annual_income_minor,
            monthly_debt_minor=request.monthly_debt_minor,
            requested_amount_minor=request.requested_amount_minor,
            currency=request.currency,
            term_months=request.term_months,
            correlation_id=request.correlation_id,
            risk_decision=risk_decision,
            idempotency_key=idempotency_key or f"loan-{request.correlation_id}",
        )
        return self._to_response(application)

    def get(self, application_id: UUID) -> LoanApplication:
        return self._to_response(self._workflow.get(application_id))

    def list_for_customer(self, customer_id: UUID, limit: int = 50) -> tuple[LoanApplication, ...]:
        return tuple(
            self._to_response(case)
            for case in self._workflow.list_for_customer(customer_id, limit)
        )

    def products(self, currency: str | None = None) -> tuple[LoanProductResponse, ...]:
        return tuple(
            LoanProductResponse(
                product_code=product.product_code,
                display_name=product.display_name,
                purpose=product.purpose,
                minimum_amount_minor=product.minimum_amount_minor,
                maximum_amount_minor=product.maximum_amount_minor,
                minimum_term_months=product.minimum_term_months,
                maximum_term_months=product.maximum_term_months,
                base_rate_percent=product.base_rate_percent,
                supported_currencies=tuple(sorted(product.supported_currencies)),
            )
            for product in self._products.list_active(currency)
        )

    def assess(
        self,
        application_id: UUID,
        customer_active: bool,
        identity_verified: bool,
    ):
        case = self._workflow.get(application_id)
        financials = FinancialSnapshot(
            annual_income_minor=case.annual_income_minor,
            monthly_debt_minor=case.monthly_debt_minor,
            requested_amount_minor=case.requested_amount_minor,
            term_months=case.term_months,
            currency=case.currency,
        )
        return assess_application(
            UnderwritingInput(
                financials=financials,
                employment_status=case.employment_status,
                customer_active=customer_active,
                customer_age_days=365,
                identity_verified=identity_verified,
                risk_decision=case.risk_decision,
                required_documents_complete=self._workflow.checklist(application_id)
                    .summary().all_required_accepted,
            ),
            DEFAULT_RULES,
        )

    def checklist(self, application_id: UUID):
        return self._workflow.checklist(application_id).summary()

    def record_review(self, application_id: UUID, review: ReviewRequest) -> LoanApplication:
        case = self._workflow.get(application_id)
        if case.assigned_reviewer != review.reviewer_id:
            raise PermissionError("Application must be assigned to this reviewer first")
        updated = self._workflow.record_recommendation(
            application_id,
            review.reviewer_id,
            review.expected_version,
            review.score,
            review.reason_codes,
        )
        return self._to_response(updated)

    def schedule(
        self,
        application_id: UUID,
        request: ScheduleRequest,
    ) -> ScheduleResponse:
        application = self._workflow.get(application_id)
        schedule = build_schedule(
            application.requested_amount_minor,
            request.annual_rate_percent,
            application.term_months,
            request.first_due_date.date(),
        )
        return ScheduleResponse(
            principal_minor=schedule.principal_minor,
            currency=application.currency,
            annual_rate_percent=schedule.annual_rate_percent,
            term_months=schedule.term_months,
            scheduled_payment_minor=schedule.scheduled_payment_minor,
            total_interest_minor=schedule.total_interest_minor,
            total_repayment_minor=schedule.total_repayment_minor,
            final_due_date=datetime.combine(
                schedule.final_due_date,
                datetime.min.time(),
                tzinfo=timezone.utc,
            ),
            installment_count=len(schedule.installments),
        )

    @staticmethod
    def _to_response(case) -> LoanApplication:
        return LoanApplication(
            loan_application_id=case.application_id,
            customer_id=case.customer_id,
            purpose=case.purpose,
            employment_status=case.employment_status,
            requested_amount_minor=case.requested_amount_minor,
            currency=case.currency,
            term_months=case.term_months,
            status=LoanStatus(case.status.value),
            version=case.version,
            submitted_at=case.created_at,
            correlation_id=case.correlation_id,
            underwriting_score=case.underwriting_score,
            reason_codes=case.reason_codes,
        )


service = LendingService()
app = FastAPI(title="Aurelia Lending Origination", version="2.0.0")


@app.get("/v1/loan-products", response_model=tuple[LoanProductResponse, ...])
def list_products(currency: Literal["USD", "EUR", "GBP"] | None = None):
    return service.products(currency)


@app.post("/v1/loan-applications", status_code=201, response_model=LoanApplication)
async def submit_loan(
    request: LoanRequest,
    idempotency_key: str = Header(
        alias="Idempotency-Key",
        min_length=8,
        max_length=80,
        pattern=r"^[A-Za-z0-9._:-]+$",
    ),
) -> LoanApplication:
    core_url = os.getenv("AURELIA_CORE_URL", "http://localhost:8083")
    risk_url = os.getenv("AURELIA_RISK_URL", "http://localhost:8085")
    try:
        async with httpx.AsyncClient(timeout=3.0) as client:
            customer_response = await client.get(f"{core_url}/v1/customers/{request.customer_id}")
            if customer_response.status_code == 404:
                raise HTTPException(status_code=422, detail="Customer does not exist")
            customer_response.raise_for_status()
            customer = customer_response.json()

            risk_response = await client.post(
                f"{risk_url}/internal/v1/risk-assessments",
                json={
                    "subjectType": "LOAN",
                    "subjectId": str(request.customer_id),
                    "amountMinor": request.requested_amount_minor,
                    "currency": request.currency,
                    "correlationId": request.correlation_id,
                    "accountAgeDays": 0,
                    "recentFailedAttempts": 0,
                },
            )
            risk_response.raise_for_status()
            risk_decision = risk_response.json()["decision"]
    except HTTPException:
        raise
    except (httpx.HTTPError, KeyError, ValueError) as exc:
        raise HTTPException(status_code=503, detail="Customer or risk service unavailable") from exc

    try:
        return service.submit(
            request,
            customer_active=customer.get("status") == "ACTIVE",
            risk_decision=risk_decision,
            idempotency_key=idempotency_key,
        )
    except ValueError as exc:
        raise HTTPException(status_code=422, detail=str(exc)) from exc


@app.get("/v1/loan-applications/{application_id}", response_model=LoanApplication)
def get_loan(application_id: UUID) -> LoanApplication:
    try:
        return service.get(application_id)
    except LookupError as exc:
        raise HTTPException(status_code=404, detail=str(exc)) from exc


@app.get("/v1/customers/{customer_id}/loan-applications", response_model=tuple[LoanApplication, ...])
def list_customer_loans(
    customer_id: UUID,
    limit: int = Query(default=50, ge=1, le=100),
) -> tuple[LoanApplication, ...]:
    return service.list_for_customer(customer_id, limit)


@app.get("/v1/loan-applications/{application_id}/documents")
def get_document_checklist(application_id: UUID):
    try:
        return service.checklist(application_id)
    except LookupError as exc:
        raise HTTPException(status_code=404, detail=str(exc)) from exc


@app.post("/internal/v1/loan-applications/{application_id}/review", response_model=LoanApplication)
def review_application(application_id: UUID, review: ReviewRequest) -> LoanApplication:
    try:
        return service.record_review(application_id, review)
    except LookupError as exc:
        raise HTTPException(status_code=404, detail=str(exc)) from exc
    except PermissionError as exc:
        raise HTTPException(status_code=403, detail=str(exc)) from exc
    except (ValueError, RuntimeError) as exc:
        raise HTTPException(status_code=409, detail=str(exc)) from exc


@app.post("/v1/loan-applications/{application_id}/repayment-schedule", response_model=ScheduleResponse)
def repayment_schedule(application_id: UUID, request: ScheduleRequest) -> ScheduleResponse:
    try:
        return service.schedule(application_id, request)
    except LookupError as exc:
        raise HTTPException(status_code=404, detail=str(exc)) from exc
    except (ValueError, ArithmeticError) as exc:
        raise HTTPException(status_code=422, detail=str(exc)) from exc

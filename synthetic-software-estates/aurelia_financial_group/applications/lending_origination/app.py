from enum import StrEnum
import os
from typing import Literal
from uuid import UUID, uuid4

import httpx
from fastapi import FastAPI, HTTPException
from pydantic import BaseModel, ConfigDict, Field


def to_camel(value: str) -> str:
    first, *rest = value.split("_")
    return first + "".join(part.capitalize() for part in rest)


class LoanStatus(StrEnum):
    SUBMITTED = "SUBMITTED"
    UNDER_REVIEW = "UNDER_REVIEW"
    APPROVED = "APPROVED"
    DECLINED = "DECLINED"


class LoanRequest(BaseModel):
    model_config = ConfigDict(alias_generator=to_camel, populate_by_name=True)

    customer_id: UUID
    requested_amount_minor: int = Field(ge=100_000, le=50_000_000, description="Integer amount in minor currency units")
    currency: Literal["USD", "EUR", "GBP"]
    term_months: int = Field(ge=6, le=360)
    correlation_id: str = Field(min_length=8, max_length=80)


class LoanApplication(BaseModel):
    model_config = ConfigDict(alias_generator=to_camel, populate_by_name=True)

    loan_application_id: UUID
    customer_id: UUID
    requested_amount_minor: int
    currency: str
    term_months: int
    status: LoanStatus


class LendingService:
    def __init__(self) -> None:
        self._applications: dict[UUID, LoanApplication] = {}

    def submit(self, request: LoanRequest, customer_active: bool, risk_decision: str) -> LoanApplication:
        if not customer_active:
            raise ValueError("Customer is not active")
        if risk_decision == "DECLINE":
            raise ValueError("Risk policy declined the application")
        if risk_decision not in {"APPROVE", "REVIEW"}:
            raise ValueError("Unsupported risk decision")
        application = LoanApplication(
            loan_application_id=uuid4(),
            customer_id=request.customer_id,
            requested_amount_minor=request.requested_amount_minor,
            currency=request.currency,
            term_months=request.term_months,
            status=LoanStatus.SUBMITTED if risk_decision == "APPROVE" else LoanStatus.UNDER_REVIEW,
        )
        self._applications[application.loan_application_id] = application
        return application

    def get(self, application_id: UUID) -> LoanApplication:
        try:
            return self._applications[application_id]
        except KeyError as exc:
            raise LookupError("Loan application not found") from exc


service = LendingService()
app = FastAPI(title="Aurelia Lending Origination", version="1.0.0")


@app.post("/v1/loan-applications", status_code=201, response_model=LoanApplication)
async def submit_loan(request: LoanRequest) -> LoanApplication:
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
        )
    except ValueError as exc:
        raise HTTPException(status_code=422, detail=str(exc)) from exc


@app.get("/v1/loan-applications/{application_id}", response_model=LoanApplication)
def get_loan(application_id: UUID) -> LoanApplication:
    try:
        return service.get(application_id)
    except LookupError as exc:
        raise HTTPException(status_code=404, detail=str(exc)) from exc

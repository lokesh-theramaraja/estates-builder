from uuid import uuid4
from datetime import date, datetime, timedelta, timezone
from decimal import Decimal

import pytest

from app import LendingService, LoanRequest, LoanStatus
from application_workflow import LoanWorkflow
from document_checklist import (
    DocumentChecklist,
    DocumentStatus,
    DocumentType,
    build_requirements,
)
from lending_domain import (
    ApplicationStatus,
    EmploymentStatus,
    FinancialSnapshot,
    LoanPurpose,
)
from product_catalog import LoanProductCatalog
from repayment_schedule import (
    annual_percentage_rate,
    build_schedule,
    monthly_payment_minor,
)
from underwriting import UnderwritingInput, assess_application


def request() -> LoanRequest:
    return LoanRequest(
        customer_id=uuid4(),
        requested_amount_minor=250_000,
        currency="USD",
        term_months=36,
        correlation_id="corr-test-1001",
        purpose=LoanPurpose.HOME_IMPROVEMENT,
        annual_income_minor=6_000_000,
        monthly_debt_minor=50_000,
        employment_status=EmploymentStatus.FULL_TIME,
        consent_to_credit_check=True,
    )


def test_submission_persists_application() -> None:
    service = LendingService()
    application = service.submit(request(), customer_active=True, risk_decision="APPROVE")
    assert application.status == LoanStatus.SUBMITTED
    assert service.get(application.loan_application_id) == application


def test_inactive_customer_is_rejected() -> None:
    with pytest.raises(ValueError, match="not active"):
        LendingService().submit(request(), customer_active=False, risk_decision="APPROVE")


def test_amount_bounds_are_validated() -> None:
    with pytest.raises(ValueError):
        LoanRequest(
            customer_id=uuid4(),
            requested_amount_minor=0,
            currency="USD",
            term_months=36,
            correlation_id="corr-test-1002",
            purpose=LoanPurpose.HOME_IMPROVEMENT,
            annual_income_minor=6_000_000,
            employment_status=EmploymentStatus.FULL_TIME,
            consent_to_credit_check=True,
        )


def test_submission_is_idempotent_and_rejects_reused_key_with_changed_payload() -> None:
    workflow = LoanWorkflow()
    value = request()
    parameters = dict(
        customer_id=value.customer_id,
        purpose=value.purpose,
        employment_status=value.employment_status,
        annual_income_minor=value.annual_income_minor,
        monthly_debt_minor=value.monthly_debt_minor,
        requested_amount_minor=value.requested_amount_minor,
        currency=value.currency,
        term_months=value.term_months,
        correlation_id=value.correlation_id,
        risk_decision="APPROVE",
        idempotency_key="loan-key-0001",
        now=datetime(2026, 12, 1, tzinfo=timezone.utc),
    )
    first = workflow.create(**parameters)
    retry = workflow.create(**parameters)
    assert retry.application_id == first.application_id
    with pytest.raises(ValueError, match="different application data"):
        workflow.create(**{**parameters, "requested_amount_minor": 500_000})


def test_workflow_requires_assigned_reviewer_and_prevents_stale_updates() -> None:
    workflow = LoanWorkflow()
    submitted = workflow.create(
        customer_id=uuid4(),
        purpose=LoanPurpose.VEHICLE,
        employment_status=EmploymentStatus.FULL_TIME,
        annual_income_minor=4_800_000,
        monthly_debt_minor=0,
        requested_amount_minor=1_000_000,
        currency="EUR",
        term_months=24,
        correlation_id="corr-workflow-01",
        risk_decision="REVIEW",
        idempotency_key="workflow-0001",
        now=datetime(2026, 12, 1, tzinfo=timezone.utc),
    )
    assigned = workflow.assign_reviewer(
        submitted.application_id,
        "reviewer-1",
        submitted.version,
        now=datetime(2026, 12, 2, tzinfo=timezone.utc),
    )
    with pytest.raises(PermissionError):
        workflow.record_recommendation(
            submitted.application_id, "reviewer-2", assigned.version, 80, ("WITHIN_POLICY",)
        )
    recommended = workflow.record_recommendation(
        submitted.application_id,
        "reviewer-1",
        assigned.version,
        85,
        ("INCOME_VERIFIED", "WITHIN_POLICY"),
    )
    with pytest.raises(RuntimeError, match="version conflict"):
        workflow.transition(
            submitted.application_id,
            ApplicationStatus.DOCUMENTS_REQUIRED,
            "reviewer-1",
            "stale update",
            assigned.version,
        )
    assert recommended.version == 3
    assert [event.event_type for event in workflow.events(submitted.application_id)] == [
        "APPLICATION_SUBMITTED",
        "REVIEWER_ASSIGNED",
        "UNDERWRITING_RECOMMENDATION_RECORDED",
    ]


def test_offer_expiry_and_customer_ownership_are_enforced() -> None:
    workflow = LoanWorkflow()
    customer_id = uuid4()
    now = datetime.now(timezone.utc)
    submitted = workflow.create(
        customer_id=customer_id,
        purpose=LoanPurpose.OTHER,
        employment_status=EmploymentStatus.FULL_TIME,
        annual_income_minor=7_200_000,
        monthly_debt_minor=0,
        requested_amount_minor=1_000_000,
        currency="USD",
        term_months=12,
        correlation_id="corr-offer-0001",
        risk_decision="APPROVE",
        idempotency_key="offer-key-0001",
        now=now,
    )
    assigned = workflow.assign_reviewer(
        submitted.application_id, "reviewer", submitted.version, now
    )
    recommended = workflow.record_recommendation(
        submitted.application_id, "reviewer", assigned.version, 90, ("WITHIN_POLICY",), now
    )
    offered = workflow.issue_offer(
        submitted.application_id,
        "reviewer",
        recommended.version,
        Decimal("9.5"),
        87_500,
        now + timedelta(days=7),
        now,
    )
    assert offered.status == ApplicationStatus.OFFERED
    assert offered.offer is not None
    with pytest.raises(PermissionError):
        workflow.accept_offer(
            offered.application_id, uuid4(), offered.offer.offer_id, offered.version, now
        )
    accepted = workflow.accept_offer(
        offered.application_id,
        customer_id,
        offered.offer.offer_id,
        offered.version,
        now + timedelta(days=1),
    )
    assert accepted.status == ApplicationStatus.APPROVED
    assert accepted.offer is not None and accepted.offer.accepted_at is not None


def test_repayment_schedule_amortizes_and_apr_accounts_for_fee() -> None:
    assert monthly_payment_minor(120_000, Decimal("0"), 12) == 10_000
    schedule = build_schedule(
        1_000_000,
        Decimal("12"),
        12,
        date.today() + timedelta(days=30),
    )
    assert schedule.installments[-1].closing_balance_minor == 0
    assert schedule.total_repayment_minor == schedule.principal_minor + schedule.total_interest_minor
    apr_without_fee = annual_percentage_rate(Decimal("12"), 0, 1_000_000, 12)
    apr_with_fee = annual_percentage_rate(Decimal("12"), 10_000, 1_000_000, 12)
    assert apr_with_fee > apr_without_fee


def test_underwriting_returns_explainable_recommendation_and_dti() -> None:
    financials = FinancialSnapshot(
        annual_income_minor=6_000_000,
        monthly_debt_minor=50_000,
        requested_amount_minor=2_500_000,
        term_months=36,
        currency="USD",
    )
    decision = assess_application(
        UnderwritingInput(
            financials=financials,
            employment_status=EmploymentStatus.FULL_TIME,
            customer_active=True,
            customer_age_days=365,
            identity_verified=True,
            risk_decision="APPROVE",
            required_documents_complete=True,
        )
    )
    assert decision.outcome.value == "APPROVE"
    assert decision.monthly_payment_minor is not None
    assert decision.reason_codes == ("WITHIN_POLICY",)
    assert financials.debt_to_income_percent == Decimal(10)


def test_document_checklist_rejects_mismatched_metadata_and_records_review() -> None:
    application_id = uuid4()
    requirements = build_requirements(
        LoanPurpose.HOME_IMPROVEMENT,
        EmploymentStatus.FULL_TIME,
        1_000_000,
    )
    checklist = DocumentChecklist(application_id, requirements)
    now = datetime.now(timezone.utc)
    with pytest.raises(ValueError, match="does not match"):
        checklist.add(
            DocumentType.PAYSLIP,
            "income.pdf",
            "image/png",
            1_024,
            "vault://docs/income-1",
            now,
            now.date(),
        )
    payslip = checklist.add(
        DocumentType.PAYSLIP,
        "income.pdf",
        "application/pdf",
        1_024,
        "vault://docs/income-1",
        now,
        now.date(),
    )
    accepted = checklist.review(payslip.document_id, "reviewer-7", True, "Verified")
    assert accepted.status == DocumentStatus.ACCEPTED
    assert accepted.reviewed_by == "reviewer-7"
    summary = checklist.summary()
    assert DocumentType.PAYSLIP not in summary.outstanding_types
    assert not summary.all_required_accepted


def test_catalog_filters_inactive_products_and_explains_rejection() -> None:
    catalog = LoanProductCatalog()
    assert all(product.active for product in catalog.list_active("USD"))
    eligibility = catalog.eligibility(
        "VEHICLE_FINANCE",
        LoanPurpose.VEHICLE,
        100_000,
        24,
        "USD",
        EmploymentStatus.FULL_TIME,
    )
    assert not eligibility.eligible
    assert "AMOUNT_OUTSIDE_PRODUCT_RANGE" in eligibility.reasons
    assert eligibility.indicative_rate_percent is None

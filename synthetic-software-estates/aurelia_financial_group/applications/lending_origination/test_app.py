from uuid import uuid4

import pytest

from app import LendingService, LoanRequest, LoanStatus


def request() -> LoanRequest:
    return LoanRequest(
        customer_id=uuid4(),
        requested_amount_minor=250_000,
        currency="USD",
        term_months=36,
        correlation_id="corr-test-1001",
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
        )

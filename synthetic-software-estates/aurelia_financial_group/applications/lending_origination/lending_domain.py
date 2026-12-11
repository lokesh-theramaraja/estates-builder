from __future__ import annotations

from dataclasses import dataclass
from decimal import Decimal
from enum import StrEnum
from typing import Final


class ApplicationStatus(StrEnum):
    SUBMITTED = "SUBMITTED"
    DOCUMENTS_REQUIRED = "DOCUMENTS_REQUIRED"
    UNDER_REVIEW = "UNDER_REVIEW"
    OFFERED = "OFFERED"
    APPROVED = "APPROVED"
    DECLINED = "DECLINED"
    WITHDRAWN = "WITHDRAWN"
    EXPIRED = "EXPIRED"


class LoanPurpose(StrEnum):
    HOME_IMPROVEMENT = "HOME_IMPROVEMENT"
    VEHICLE = "VEHICLE"
    DEBT_CONSOLIDATION = "DEBT_CONSOLIDATION"
    EDUCATION = "EDUCATION"
    SMALL_BUSINESS = "SMALL_BUSINESS"
    OTHER = "OTHER"


class EmploymentStatus(StrEnum):
    FULL_TIME = "FULL_TIME"
    PART_TIME = "PART_TIME"
    SELF_EMPLOYED = "SELF_EMPLOYED"
    RETIRED = "RETIRED"
    OTHER = "OTHER"


class DecisionOutcome(StrEnum):
    REFER = "REFER"
    APPROVE = "APPROVE"
    DECLINE = "DECLINE"


ALLOWED_TRANSITIONS: Final[dict[ApplicationStatus, frozenset[ApplicationStatus]]] = {
    ApplicationStatus.SUBMITTED: frozenset({
        ApplicationStatus.DOCUMENTS_REQUIRED,
        ApplicationStatus.UNDER_REVIEW,
        ApplicationStatus.DECLINED,
        ApplicationStatus.WITHDRAWN,
    }),
    ApplicationStatus.DOCUMENTS_REQUIRED: frozenset({
        ApplicationStatus.UNDER_REVIEW,
        ApplicationStatus.DECLINED,
        ApplicationStatus.WITHDRAWN,
    }),
    ApplicationStatus.UNDER_REVIEW: frozenset({
        ApplicationStatus.DOCUMENTS_REQUIRED,
        ApplicationStatus.OFFERED,
        ApplicationStatus.APPROVED,
        ApplicationStatus.DECLINED,
        ApplicationStatus.WITHDRAWN,
    }),
    ApplicationStatus.OFFERED: frozenset({
        ApplicationStatus.APPROVED,
        ApplicationStatus.DECLINED,
        ApplicationStatus.WITHDRAWN,
        ApplicationStatus.EXPIRED,
    }),
    ApplicationStatus.APPROVED: frozenset(),
    ApplicationStatus.DECLINED: frozenset(),
    ApplicationStatus.WITHDRAWN: frozenset(),
    ApplicationStatus.EXPIRED: frozenset(),
}


@dataclass(frozen=True, slots=True)
class FinancialSnapshot:
    annual_income_minor: int
    monthly_debt_minor: int
    requested_amount_minor: int
    term_months: int
    currency: str

    def __post_init__(self) -> None:
        if self.annual_income_minor < 12:
            raise ValueError("Annual income must provide at least one minor unit per month")
        if self.monthly_debt_minor < 0:
            raise ValueError("Monthly debt cannot be negative")
        if self.requested_amount_minor <= 0:
            raise ValueError("Requested amount must be positive")
        if not 6 <= self.term_months <= 360:
            raise ValueError("Loan term must be from 6 to 360 months")
        if self.currency not in {"USD", "EUR", "GBP"}:
            raise ValueError("Currency is not supported")

    @property
    def monthly_income_minor(self) -> int:
        return self.annual_income_minor // 12

    @property
    def debt_to_income_percent(self) -> Decimal:
        return (
            Decimal(self.monthly_debt_minor)
            * Decimal(100)
            / Decimal(self.monthly_income_minor)
        )

    def monthly_payment(self, annual_rate_percent: Decimal) -> int:
        from repayment_schedule import monthly_payment_minor

        return monthly_payment_minor(
            self.requested_amount_minor,
            annual_rate_percent,
            self.term_months,
        )

    def total_monthly_obligations(self, annual_rate_percent: Decimal) -> int:
        return self.monthly_debt_minor + self.monthly_payment(annual_rate_percent)

    def affordability_ratio_percent(self, annual_rate_percent: Decimal) -> Decimal:
        return (
            Decimal(self.total_monthly_obligations(annual_rate_percent))
            * Decimal(100)
            / Decimal(self.monthly_income_minor)
        )


def validate_application_transition(
    current: ApplicationStatus,
    target: ApplicationStatus,
) -> None:
    if target not in ALLOWED_TRANSITIONS[current]:
        raise ValueError(f"Transition {current.value} -> {target.value} is not allowed")


def normalized_currency(value: str) -> str:
    normalized = value.strip().upper()
    if normalized not in {"USD", "EUR", "GBP"}:
        raise ValueError("Currency must be USD, EUR, or GBP")
    return normalized


def masked_application_reference(application_id: str) -> str:
    compact = "".join(character for character in application_id if character.isalnum())
    if len(compact) < 8:
        raise ValueError("Application identifier is too short to display")
    return f"AFG-{compact[-8:].upper()}"

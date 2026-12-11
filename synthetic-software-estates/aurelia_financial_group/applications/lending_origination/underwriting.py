from __future__ import annotations

from dataclasses import dataclass
from decimal import Decimal

from lending_domain import DecisionOutcome, EmploymentStatus, FinancialSnapshot


@dataclass(frozen=True, slots=True)
class UnderwritingRules:
    policy_version: str
    maximum_debt_to_income_percent: Decimal
    review_debt_to_income_percent: Decimal
    maximum_loan_to_annual_income: Decimal
    maximum_term_months: int
    minimum_customer_age_days: int
    minimum_monthly_income_minor: int
    minimum_score_for_offer: int
    maximum_score_for_offer: int
    base_annual_rate_basis_points: int
    maximum_annual_rate_basis_points: int

    def __post_init__(self) -> None:
        if not self.policy_version.strip():
            raise ValueError("Policy version is required")
        if not Decimal(0) < self.review_debt_to_income_percent < self.maximum_debt_to_income_percent <= Decimal(100):
            raise ValueError("Debt-to-income policy thresholds are inconsistent")
        if self.maximum_loan_to_annual_income <= 0:
            raise ValueError("Loan-to-income ratio must be positive")
        if not 6 <= self.maximum_term_months <= 360:
            raise ValueError("Maximum term must be between 6 and 360 months")
        if self.minimum_customer_age_days < 0:
            raise ValueError("Customer age cannot be negative")
        if self.minimum_monthly_income_minor < 0:
            raise ValueError("Minimum monthly income cannot be negative")
        if not 0 <= self.minimum_score_for_offer < self.maximum_score_for_offer <= 100:
            raise ValueError("Credit score thresholds are inconsistent")
        if not 0 <= self.base_annual_rate_basis_points <= self.maximum_annual_rate_basis_points <= 10_000:
            raise ValueError("Rate policy is inconsistent")


DEFAULT_RULES = UnderwritingRules(
    policy_version="retail-loan-sample-2026-01",
    maximum_debt_to_income_percent=Decimal("50"),
    review_debt_to_income_percent=Decimal("40"),
    maximum_loan_to_annual_income=Decimal("5"),
    maximum_term_months=360,
    minimum_customer_age_days=30,
    minimum_monthly_income_minor=100_000,
    minimum_score_for_offer=60,
    maximum_score_for_offer=79,
    base_annual_rate_basis_points=1_250,
    maximum_annual_rate_basis_points=2_400,
)


@dataclass(frozen=True, slots=True)
class UnderwritingInput:
    financials: FinancialSnapshot
    employment_status: EmploymentStatus
    customer_active: bool
    customer_age_days: int
    identity_verified: bool
    risk_decision: str
    required_documents_complete: bool = True
    existing_delinquency: bool = False


@dataclass(frozen=True, slots=True)
class UnderwritingReason:
    code: str
    detail: str
    severity: str


@dataclass(frozen=True, slots=True)
class UnderwritingDecision:
    outcome: DecisionOutcome
    score: int
    reason_codes: tuple[str, ...]
    reasons: tuple[UnderwritingReason, ...]
    policy_version: str
    annual_rate_basis_points: int | None
    monthly_payment_minor: int | None
    debt_to_income_percent: Decimal
    review_required: bool


def assess_application(
    application: UnderwritingInput,
    rules: UnderwritingRules = DEFAULT_RULES,
) -> UnderwritingDecision:
    if application.customer_age_days < 0:
        raise ValueError("Customer age in days cannot be negative")
    if application.risk_decision not in {"APPROVE", "REVIEW", "DECLINE"}:
        raise ValueError("Risk decision is not recognized")

    facts = application.financials
    reasons: list[UnderwritingReason] = []
    score = 100
    hard_decline = False
    needs_review = False

    if not application.customer_active:
        reasons.append(_reason("CUSTOMER_NOT_ACTIVE", "Customer account is not active.", "DECLINE"))
        hard_decline = True
    if not application.identity_verified:
        reasons.append(_reason("IDENTITY_NOT_VERIFIED", "Identity verification is incomplete.", "REFER"))
        needs_review = True
    if application.risk_decision == "DECLINE":
        reasons.append(_reason("FRAUD_RISK_DECLINED", "Fraud and Risk declined the application.", "DECLINE"))
        hard_decline = True
    elif application.risk_decision == "REVIEW":
        reasons.append(_reason("FRAUD_RISK_REVIEW", "Fraud and Risk requested manual review.", "REFER"))
        needs_review = True
    else:
        score -= 5

    if application.customer_age_days < rules.minimum_customer_age_days:
        reasons.append(_reason("NEW_CUSTOMER", "Customer relationship is too recent for automatic offer.", "REFER"))
        needs_review = True

    if facts.monthly_income_minor < rules.minimum_monthly_income_minor:
        reasons.append(_reason("INCOME_BELOW_POLICY_MINIMUM", "Verified monthly income is below the policy threshold.", "DECLINE"))
        hard_decline = True

    ratio = facts.debt_to_income_percent
    if ratio > rules.maximum_debt_to_income_percent:
        reasons.append(_reason("DEBT_TO_INCOME_TOO_HIGH", "Existing monthly debts exceed the policy affordability limit.", "DECLINE"))
        hard_decline = True
    elif ratio > rules.review_debt_to_income_percent:
        reasons.append(_reason("DEBT_TO_INCOME_REVIEW", "Debt-to-income ratio requires a manual affordability review.", "REFER"))
        score -= 20
        needs_review = True
    else:
        score -= min(25, int(ratio // Decimal("2")))

    loan_to_income = Decimal(facts.requested_amount_minor) / Decimal(facts.annual_income_minor)
    if loan_to_income > rules.maximum_loan_to_annual_income:
        reasons.append(_reason("LOAN_TO_INCOME_TOO_HIGH", "Requested amount exceeds the policy income multiple.", "DECLINE"))
        hard_decline = True
    elif loan_to_income > Decimal("3"):
        reasons.append(_reason("HIGH_LOAN_TO_INCOME", "Requested amount is high relative to annual income.", "REFER"))
        score -= 15
        needs_review = True

    if facts.term_months > rules.maximum_term_months:
        reasons.append(_reason("TERM_OUTSIDE_POLICY", "Requested term exceeds the maximum permitted term.", "DECLINE"))
        hard_decline = True
    if application.employment_status == EmploymentStatus.OTHER:
        score -= 10
        reasons.append(_reason("EMPLOYMENT_INFORMATION_REVIEW", "Employment information needs additional verification.", "REFER"))
        needs_review = True
    elif application.employment_status == EmploymentStatus.SELF_EMPLOYED:
        score -= 5
        reasons.append(_reason("SELF_EMPLOYMENT_INCOME_CHECK", "Self-employment income requires document verification.", "REFER"))
        needs_review = True
    if application.existing_delinquency:
        score -= 35
        reasons.append(_reason("EXISTING_DELINQUENCY", "An existing delinquency requires an underwriter decision.", "REFER"))
        needs_review = True
    if not application.required_documents_complete:
        reasons.append(_reason("DOCUMENTS_INCOMPLETE", "Required supporting documents are incomplete.", "REFER"))
        needs_review = True

    score = max(0, min(100, score))
    if hard_decline:
        outcome = DecisionOutcome.DECLINE
        rate = None
        payment = None
    elif needs_review or score < rules.minimum_score_for_offer:
        outcome = DecisionOutcome.REFER
        rate = None
        payment = None
    elif score >= rules.maximum_score_for_offer:
        outcome = DecisionOutcome.APPROVE
        rate = rules.base_annual_rate_basis_points
        payment = _estimate_payment(facts.requested_amount_minor, rate, facts.term_months)
    else:
        outcome = DecisionOutcome.APPROVE
        spread = (rules.maximum_score_for_offer - score) * 25
        rate = min(rules.maximum_annual_rate_basis_points, rules.base_annual_rate_basis_points + spread)
        payment = _estimate_payment(facts.requested_amount_minor, rate, facts.term_months)

    if not reasons:
        reasons.append(_reason("WITHIN_POLICY", "Application is within the illustrative policy thresholds.", "INFO"))
    return UnderwritingDecision(
        outcome=outcome,
        score=score,
        reason_codes=tuple(reason.code for reason in reasons),
        reasons=tuple(reasons),
        policy_version=rules.policy_version,
        annual_rate_basis_points=rate,
        monthly_payment_minor=payment,
        debt_to_income_percent=ratio,
        review_required=outcome == DecisionOutcome.REFER,
    )


def _estimate_payment(principal_minor: int, rate_basis_points: int, term_months: int) -> int:
    from repayment_schedule import monthly_payment_minor

    return monthly_payment_minor(
        principal_minor,
        Decimal(rate_basis_points) / Decimal(100),
        term_months,
    )


def _reason(code: str, detail: str, severity: str) -> UnderwritingReason:
    return UnderwritingReason(code=code, detail=detail, severity=severity)


def score_band(score: int) -> str:
    if not 0 <= score <= 100:
        raise ValueError("Score must be from 0 to 100")
    if score < 40:
        return "HIGH_RISK"
    if score < 60:
        return "ELEVATED"
    if score < 80:
        return "STANDARD"
    return "PREFERRED"

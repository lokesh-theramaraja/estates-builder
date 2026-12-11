from __future__ import annotations

from calendar import monthrange
from dataclasses import dataclass
from datetime import date
from decimal import Decimal, ROUND_CEILING, ROUND_HALF_UP, localcontext


ZERO = Decimal("0")
ONE = Decimal("1")
MINIMUM_TERM_MONTHS = 1
MAXIMUM_TERM_MONTHS = 600


@dataclass(frozen=True, slots=True)
class RepaymentRow:
    sequence: int
    due_date: date
    opening_balance_minor: int
    scheduled_payment_minor: int
    interest_minor: int
    principal_minor: int
    closing_balance_minor: int


@dataclass(frozen=True, slots=True)
class RepaymentSchedule:
    principal_minor: int
    annual_rate_percent: Decimal
    term_months: int
    scheduled_payment_minor: int
    total_interest_minor: int
    total_repayment_minor: int
    final_due_date: date
    installments: tuple[RepaymentRow, ...]


@dataclass(frozen=True, slots=True)
class PayoffQuote:
    principal_outstanding_minor: int
    accrued_interest_minor: int
    fees_minor: int
    total_payoff_minor: int
    quote_date: date
    valid_until: date


def monthly_payment_minor(
    principal_minor: int,
    annual_rate_percent: Decimal,
    term_months: int,
) -> int:
    validate_schedule_inputs(principal_minor, annual_rate_percent, term_months)
    with localcontext() as context:
        context.prec = 40
        principal = Decimal(principal_minor)
        monthly_rate = annual_rate_percent / Decimal(100) / Decimal(12)
        if monthly_rate == ZERO:
            return int((principal / Decimal(term_months)).to_integral_value(rounding=ROUND_CEILING))
        growth = (ONE + monthly_rate) ** term_months
        payment = principal * monthly_rate * growth / (growth - ONE)
        return int(payment.to_integral_value(rounding=ROUND_CEILING))


def build_schedule(
    principal_minor: int,
    annual_rate_percent: Decimal,
    term_months: int,
    first_due_date: date,
) -> RepaymentSchedule:
    validate_schedule_inputs(principal_minor, annual_rate_percent, term_months)
    if first_due_date < date.today():
        raise ValueError("First due date cannot be in the past")
    payment_minor = monthly_payment_minor(principal_minor, annual_rate_percent, term_months)
    monthly_rate = annual_rate_percent / Decimal(100) / Decimal(12)
    balance = principal_minor
    interest_total = 0
    rows: list[RepaymentRow] = []
    with localcontext() as context:
        context.prec = 40
        for sequence in range(1, term_months + 1):
            opening = balance
            interest = int(
                (Decimal(opening) * monthly_rate).to_integral_value(rounding=ROUND_HALF_UP)
            )
            scheduled = min(payment_minor, opening + interest)
            principal_paid = scheduled - interest
            if principal_paid <= 0:
                raise ValueError("Payment does not reduce principal; review the requested term and rate")
            balance = max(0, opening - principal_paid)
            interest_total += interest
            rows.append(
                RepaymentRow(
                    sequence=sequence,
                    due_date=add_months(first_due_date, sequence - 1),
                    opening_balance_minor=opening,
                    scheduled_payment_minor=scheduled,
                    interest_minor=interest,
                    principal_minor=principal_paid,
                    closing_balance_minor=balance,
                )
            )
            if balance == 0:
                break
    if balance != 0:
        raise ArithmeticError("Repayment schedule did not amortize within the requested term")
    return RepaymentSchedule(
        principal_minor=principal_minor,
        annual_rate_percent=annual_rate_percent,
        term_months=len(rows),
        scheduled_payment_minor=payment_minor,
        total_interest_minor=interest_total,
        total_repayment_minor=principal_minor + interest_total,
        final_due_date=rows[-1].due_date,
        installments=tuple(rows),
    )


def quote_payoff(
    principal_outstanding_minor: int,
    accrued_interest_minor: int,
    fees_minor: int,
    quote_date: date,
    validity_days: int = 7,
) -> PayoffQuote:
    if principal_outstanding_minor < 0 or accrued_interest_minor < 0 or fees_minor < 0:
        raise ValueError("Payoff components cannot be negative")
    if validity_days < 1 or validity_days > 30:
        raise ValueError("Payoff quote validity must be from 1 to 30 days")
    total = principal_outstanding_minor + accrued_interest_minor + fees_minor
    if total > 2**63 - 1:
        raise OverflowError("Payoff total exceeds the supported range")
    from datetime import timedelta

    return PayoffQuote(
        principal_outstanding_minor=principal_outstanding_minor,
        accrued_interest_minor=accrued_interest_minor,
        fees_minor=fees_minor,
        total_payoff_minor=total,
        quote_date=quote_date,
        valid_until=quote_date + timedelta(days=validity_days),
    )


def annual_percentage_rate(
    annual_nominal_rate_percent: Decimal,
    upfront_fee_minor: int,
    principal_minor: int,
    term_months: int,
) -> Decimal:
    if annual_nominal_rate_percent < ZERO or annual_nominal_rate_percent > Decimal(100):
        raise ValueError("Nominal rate must be between zero and 100 percent")
    if principal_minor <= 0 or upfront_fee_minor < 0 or upfront_fee_minor >= principal_minor:
        raise ValueError("Loan principal and upfront fee are inconsistent")
    if term_months < MINIMUM_TERM_MONTHS or term_months > MAXIMUM_TERM_MONTHS:
        raise ValueError("Term must be from 1 to 600 months")
    effective_principal = Decimal(principal_minor - upfront_fee_minor)
    payment = Decimal(
        monthly_payment_minor(principal_minor, annual_nominal_rate_percent, term_months)
    )
    with localcontext() as context:
        context.prec = 40
        low = ZERO
        high = Decimal("1")
        for _ in range(120):
            mid = (low + high) / Decimal(2)
            factor = (ONE + mid) ** term_months
            present_value = (
                payment * (factor - ONE) / (mid * factor)
                if mid
                else payment * term_months
            )
            if present_value > effective_principal:
                low = mid
            else:
                high = mid
        effective = (low + high) / Decimal(2)
        return (effective * Decimal(12) * Decimal(100)).quantize(Decimal("0.01"))


def add_months(value: date, months: int) -> date:
    if months < 0:
        raise ValueError("Month offset cannot be negative")
    month_index = value.month - 1 + months
    year = value.year + month_index // 12
    month = month_index % 12 + 1
    day = min(value.day, monthrange(year, month)[1])
    return date(year, month, day)


def validate_schedule_inputs(
    principal_minor: int,
    annual_rate_percent: Decimal,
    term_months: int,
) -> None:
    if not isinstance(principal_minor, int) or principal_minor <= 0:
        raise ValueError("Principal must be a positive integer in minor units")
    if not isinstance(annual_rate_percent, Decimal):
        raise TypeError("Annual rate must use Decimal arithmetic")
    if annual_rate_percent < ZERO or annual_rate_percent > Decimal(100):
        raise ValueError("Annual rate must be between zero and 100 percent")
    if term_months < MINIMUM_TERM_MONTHS or term_months > MAXIMUM_TERM_MONTHS:
        raise ValueError("Term must be from 1 to 600 months")

from __future__ import annotations

from dataclasses import dataclass, replace
from datetime import date, datetime, timedelta, timezone
from decimal import Decimal
from threading import RLock
from uuid import UUID, uuid4

from document_checklist import DocumentChecklist, build_requirements
from lending_domain import (
    ALLOWED_TRANSITIONS,
    ApplicationStatus,
    EmploymentStatus,
    FinancialSnapshot,
    LoanPurpose,
    validate_application_transition,
)


@dataclass(frozen=True, slots=True)
class LoanOffer:
    offer_id: UUID
    application_id: UUID
    principal_minor: int
    currency: str
    annual_rate_percent: Decimal
    term_months: int
    monthly_payment_minor: int
    total_repayment_minor: int
    expires_at: datetime
    accepted_at: datetime | None = None


@dataclass(frozen=True, slots=True)
class LoanCase:
    application_id: UUID
    customer_id: UUID
    purpose: LoanPurpose
    employment_status: EmploymentStatus
    annual_income_minor: int
    monthly_debt_minor: int
    requested_amount_minor: int
    currency: str
    term_months: int
    status: ApplicationStatus
    assigned_reviewer: str | None
    created_at: datetime
    updated_at: datetime
    correlation_id: str
    version: int
    risk_decision: str
    underwriting_score: int | None = None
    reason_codes: tuple[str, ...] = ()
    offer: LoanOffer | None = None
    withdrawn_reason: str | None = None

    @property
    def financial_snapshot(self) -> FinancialSnapshot:
        return FinancialSnapshot(
            annual_income_minor=self.annual_income_minor,
            monthly_debt_minor=self.monthly_debt_minor,
            requested_amount_minor=self.requested_amount_minor,
            term_months=self.term_months,
            currency=self.currency,
        )


@dataclass(frozen=True, slots=True)
class ApplicationEvent:
    event_id: UUID
    application_id: UUID
    actor: str
    event_type: str
    previous_status: ApplicationStatus | None
    current_status: ApplicationStatus
    note: str
    occurred_at: datetime
    version: int


class LoanWorkflow:
    def __init__(self, maximum_events_per_application: int = 500) -> None:
        if not 1 <= maximum_events_per_application <= 5_000:
            raise ValueError("Application event capacity must be from 1 to 5,000")
        self._cases: dict[UUID, LoanCase] = {}
        self._events: dict[UUID, list[ApplicationEvent]] = {}
        self._idempotency: dict[str, tuple[UUID, tuple[object, ...]]] = {}
        self._checklists: dict[UUID, DocumentChecklist] = {}
        self._maximum_events = maximum_events_per_application
        self._lock = RLock()

    def create(
        self,
        customer_id: UUID,
        purpose: LoanPurpose,
        employment_status: EmploymentStatus,
        annual_income_minor: int,
        monthly_debt_minor: int,
        requested_amount_minor: int,
        currency: str,
        term_months: int,
        correlation_id: str,
        risk_decision: str,
        idempotency_key: str,
        now: datetime | None = None,
    ) -> LoanCase:
        created_at = _aware_utc(now or datetime.now(timezone.utc))
        request_fingerprint = (
            customer_id,
            purpose,
            employment_status,
            annual_income_minor,
            monthly_debt_minor,
            requested_amount_minor,
            currency,
            term_months,
            correlation_id,
            risk_decision,
        )
        _validate_idempotency_key(idempotency_key)
        _validate_application_fields(
            customer_id,
            purpose,
            employment_status,
            annual_income_minor,
            monthly_debt_minor,
            requested_amount_minor,
            currency,
            term_months,
            correlation_id,
            risk_decision,
        )
        with self._lock:
            previous = self._idempotency.get(idempotency_key)
            if previous:
                application_id, fingerprint = previous
                if fingerprint != request_fingerprint:
                    raise ValueError("Idempotency key was reused for different application data")
                return self._cases[application_id]
            application_id = uuid4()
            case = LoanCase(
                application_id=application_id,
                customer_id=customer_id,
                purpose=purpose,
                employment_status=employment_status,
                annual_income_minor=annual_income_minor,
                monthly_debt_minor=monthly_debt_minor,
                requested_amount_minor=requested_amount_minor,
                currency=currency,
                term_months=term_months,
                status=ApplicationStatus.SUBMITTED,
                assigned_reviewer=None,
                created_at=created_at,
                updated_at=created_at,
                correlation_id=correlation_id,
                version=1,
                risk_decision=risk_decision,
            )
            checklist = DocumentChecklist(
                application_id,
                build_requirements(purpose, employment_status, requested_amount_minor),
            )
            self._cases[application_id] = case
            self._events[application_id] = []
            self._checklists[application_id] = checklist
            self._idempotency[idempotency_key] = (application_id, request_fingerprint)
            self._append_event(case, "CUSTOMER", "APPLICATION_SUBMITTED", "", None)
            return case

    def get(self, application_id: UUID) -> LoanCase:
        with self._lock:
            try:
                return self._cases[application_id]
            except KeyError as exc:
                raise LookupError("Loan application was not found") from exc

    def list_for_customer(
        self,
        customer_id: UUID,
        limit: int = 50,
        before: datetime | None = None,
    ) -> tuple[LoanCase, ...]:
        if not 1 <= limit <= 100:
            raise ValueError("Application page size must be from 1 to 100")
        cutoff = _aware_utc(before) if before else None
        with self._lock:
            matches = [
                case for case in self._cases.values()
                if case.customer_id == customer_id and (cutoff is None or case.created_at < cutoff)
            ]
            matches.sort(key=lambda case: case.created_at, reverse=True)
            return tuple(matches[:limit])

    def assign_reviewer(
        self,
        application_id: UUID,
        reviewer_id: str,
        expected_version: int,
        now: datetime | None = None,
    ) -> LoanCase:
        reviewer = _required_text(reviewer_id, 120, "Reviewer identifier")
        with self._lock:
            case = self._get_versioned(application_id, expected_version)
            if case.status not in {ApplicationStatus.SUBMITTED, ApplicationStatus.UNDER_REVIEW}:
                raise ValueError("Application cannot be assigned in its current state")
            updated = replace(
                case,
                status=ApplicationStatus.UNDER_REVIEW,
                assigned_reviewer=reviewer,
                updated_at=_aware_utc(now or datetime.now(timezone.utc)),
                version=case.version + 1,
            )
            self._cases[application_id] = updated
            self._append_event(
                updated,
                reviewer,
                "REVIEWER_ASSIGNED",
                "Application assigned to authorized reviewer.",
                case.status,
            )
            return updated

    def record_recommendation(
        self,
        application_id: UUID,
        reviewer_id: str,
        expected_version: int,
        score: int,
        reason_codes: tuple[str, ...],
        now: datetime | None = None,
    ) -> LoanCase:
        reviewer = _required_text(reviewer_id, 120, "Reviewer identifier")
        if not 0 <= score <= 100:
            raise ValueError("Underwriting score must be from 0 to 100")
        if not reason_codes or len(reason_codes) > 30:
            raise ValueError("Underwriting reason codes are required")
        if any(not code or len(code) > 80 for code in reason_codes):
            raise ValueError("Underwriting reason code is invalid")
        with self._lock:
            case = self._get_versioned(application_id, expected_version)
            if case.status != ApplicationStatus.UNDER_REVIEW:
                raise ValueError("Application must be under review before recording a recommendation")
            if case.assigned_reviewer != reviewer:
                raise PermissionError("Only the assigned reviewer can record a recommendation")
            updated = replace(
                case,
                underwriting_score=score,
                reason_codes=tuple(dict.fromkeys(reason_codes)),
                updated_at=_aware_utc(now or datetime.now(timezone.utc)),
                version=case.version + 1,
            )
            self._cases[application_id] = updated
            self._append_event(
                updated,
                reviewer,
                "UNDERWRITING_RECOMMENDATION_RECORDED",
                ",".join(updated.reason_codes),
                case.status,
            )
            return updated

    def issue_offer(
        self,
        application_id: UUID,
        reviewer_id: str,
        expected_version: int,
        annual_rate_percent: Decimal,
        monthly_payment_minor: int,
        expires_at: datetime,
        now: datetime | None = None,
    ) -> LoanCase:
        reviewer = _required_text(reviewer_id, 120, "Reviewer identifier")
        current_time = _aware_utc(now or datetime.now(timezone.utc))
        expiry = _aware_utc(expires_at)
        if not current_time < expiry <= current_time + timedelta(days=30):
            raise ValueError("Offer must expire within 30 days")
        if annual_rate_percent < 0 or annual_rate_percent > Decimal(100):
            raise ValueError("Offer rate must be from 0 to 100 percent")
        if monthly_payment_minor <= 0:
            raise ValueError("Offer installment must be positive")
        with self._lock:
            case = self._get_versioned(application_id, expected_version)
            if case.status != ApplicationStatus.UNDER_REVIEW:
                raise ValueError("Application must be under review before an offer can be issued")
            if case.assigned_reviewer != reviewer:
                raise PermissionError("Only the assigned reviewer can issue an offer")
            if case.underwriting_score is None or case.underwriting_score < 60:
                raise ValueError("A qualifying underwriting recommendation is required")
            offer = LoanOffer(
                offer_id=uuid4(),
                application_id=application_id,
                principal_minor=case.requested_amount_minor,
                currency=case.currency,
                annual_rate_percent=annual_rate_percent,
                term_months=case.term_months,
                monthly_payment_minor=monthly_payment_minor,
                total_repayment_minor=monthly_payment_minor * case.term_months,
                expires_at=expiry,
            )
            updated = replace(
                case,
                status=ApplicationStatus.OFFERED,
                offer=offer,
                updated_at=current_time,
                version=case.version + 1,
            )
            self._cases[application_id] = updated
            self._append_event(updated, reviewer, "OFFER_ISSUED", str(offer.offer_id), case.status)
            return updated

    def accept_offer(
        self,
        application_id: UUID,
        customer_id: UUID,
        offer_id: UUID,
        expected_version: int,
        now: datetime | None = None,
    ) -> LoanCase:
        current_time = _aware_utc(now or datetime.now(timezone.utc))
        with self._lock:
            case = self._get_versioned(application_id, expected_version)
            if case.customer_id != customer_id:
                raise PermissionError("Application does not belong to this customer")
            if case.status != ApplicationStatus.OFFERED or case.offer is None:
                raise ValueError("Application has no open offer")
            if case.offer.offer_id != offer_id:
                raise ValueError("Offer identifier does not match the current offer")
            if current_time >= case.offer.expires_at:
                expired = replace(
                    case,
                    status=ApplicationStatus.EXPIRED,
                    updated_at=current_time,
                    version=case.version + 1,
                )
                self._cases[application_id] = expired
                self._append_event(expired, str(customer_id), "OFFER_EXPIRED", "", case.status)
                raise ValueError("Offer has expired")
            accepted_offer = replace(case.offer, accepted_at=current_time)
            updated = replace(
                case,
                status=ApplicationStatus.APPROVED,
                offer=accepted_offer,
                updated_at=current_time,
                version=case.version + 1,
            )
            self._cases[application_id] = updated
            self._append_event(updated, str(customer_id), "OFFER_ACCEPTED", "", case.status)
            return updated

    def withdraw(
        self,
        application_id: UUID,
        customer_id: UUID,
        reason: str,
        expected_version: int,
        now: datetime | None = None,
    ) -> LoanCase:
        note = _required_text(reason, 500, "Withdrawal reason")
        with self._lock:
            case = self._get_versioned(application_id, expected_version)
            if case.customer_id != customer_id:
                raise PermissionError("Application does not belong to this customer")
            if ApplicationStatus.WITHDRAWN not in ALLOWED_TRANSITIONS[case.status]:
                raise ValueError("Application cannot be withdrawn in its current state")
            updated = replace(
                case,
                status=ApplicationStatus.WITHDRAWN,
                withdrawn_reason=note,
                updated_at=_aware_utc(now or datetime.now(timezone.utc)),
                version=case.version + 1,
            )
            self._cases[application_id] = updated
            self._append_event(updated, str(customer_id), "APPLICATION_WITHDRAWN", note, case.status)
            return updated

    def events(self, application_id: UUID) -> tuple[ApplicationEvent, ...]:
        with self._lock:
            if application_id not in self._cases:
                raise LookupError("Loan application was not found")
            return tuple(self._events[application_id])

    def checklist(self, application_id: UUID) -> DocumentChecklist:
        with self._lock:
            try:
                return self._checklists[application_id]
            except KeyError as exc:
                raise LookupError("Loan application was not found") from exc

    def transition(
        self,
        application_id: UUID,
        target: ApplicationStatus,
        actor: str,
        note: str,
        expected_version: int,
        now: datetime | None = None,
    ) -> LoanCase:
        actor = _required_text(actor, 120, "Actor")
        normalized_note = _required_text(note, 500, "Transition note")
        with self._lock:
            case = self._get_versioned(application_id, expected_version)
            validate_application_transition(case.status, target)
            updated = replace(
                case,
                status=target,
                updated_at=_aware_utc(now or datetime.now(timezone.utc)),
                version=case.version + 1,
            )
            self._cases[application_id] = updated
            self._append_event(updated, actor, "STATUS_CHANGED", normalized_note, case.status)
            return updated

    def _get_versioned(self, application_id: UUID, expected_version: int) -> LoanCase:
        case = self._cases.get(application_id)
        if case is None:
            raise LookupError("Loan application was not found")
        if case.version != expected_version:
            raise RuntimeError("Application version conflict; reload before retrying")
        return case

    def _append_event(
        self,
        case: LoanCase,
        actor: str,
        event_type: str,
        note: str,
        previous_status: ApplicationStatus | None,
    ) -> None:
        events = self._events[case.application_id]
        events.append(
            ApplicationEvent(
                event_id=uuid4(),
                application_id=case.application_id,
                actor=actor,
                event_type=event_type,
                previous_status=previous_status,
                current_status=case.status,
                note=note,
                occurred_at=case.updated_at,
                version=case.version,
            )
        )
        del events[:-self._maximum_events]


def _validate_application_fields(
    customer_id: UUID,
    purpose: LoanPurpose,
    employment_status: EmploymentStatus,
    annual_income_minor: int,
    monthly_debt_minor: int,
    requested_amount_minor: int,
    currency: str,
    term_months: int,
    correlation_id: str,
    risk_decision: str,
) -> None:
    if not isinstance(customer_id, UUID):
        raise ValueError("Customer identifier must be a UUID")
    if not isinstance(purpose, LoanPurpose) or not isinstance(employment_status, EmploymentStatus):
        raise ValueError("Application purpose and employment status are required")
    if annual_income_minor < 12 or monthly_debt_minor < 0:
        raise ValueError("Income must be positive and monthly debt cannot be negative")
    if not 100_000 <= requested_amount_minor <= 50_000_000:
        raise ValueError("Requested amount is outside supported bounds")
    if currency not in {"USD", "EUR", "GBP"}:
        raise ValueError("Currency is not supported")
    if not 6 <= term_months <= 360:
        raise ValueError("Loan term is outside supported bounds")
    _required_text(correlation_id, 80, "Correlation identifier")
    if risk_decision not in {"APPROVE", "REVIEW"}:
        raise ValueError("Risk decision does not permit application submission")
    FinancialSnapshot(
        annual_income_minor=annual_income_minor,
        monthly_debt_minor=monthly_debt_minor,
        requested_amount_minor=requested_amount_minor,
        term_months=term_months,
        currency=currency,
    )


def _validate_idempotency_key(value: str) -> None:
    if not value or len(value) < 8 or len(value) > 80:
        raise ValueError("Idempotency key must be 8-80 characters")
    if any(not (character.isascii() and (character.isalnum() or character in "._:-")) for character in value):
        raise ValueError("Idempotency key contains unsupported characters")


def _required_text(value: str, maximum: int, label: str) -> str:
    normalized = value.strip()
    if not normalized or len(normalized) > maximum:
        raise ValueError(f"{label} must contain 1-{maximum} characters")
    return normalized


def _aware_utc(value: datetime) -> datetime:
    if value.tzinfo is None:
        raise ValueError("Timestamp must include a timezone")
    return value.astimezone(timezone.utc)

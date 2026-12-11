from __future__ import annotations

from dataclasses import dataclass, replace
from datetime import date, datetime, timedelta, timezone
from enum import StrEnum
from pathlib import PurePath
from threading import RLock
from uuid import UUID, uuid4

from lending_domain import EmploymentStatus, LoanPurpose


class DocumentType(StrEnum):
    IDENTITY = "IDENTITY"
    ADDRESS = "ADDRESS"
    PAYSLIP = "PAYSLIP"
    TAX_RETURN = "TAX_RETURN"
    BANK_STATEMENT = "BANK_STATEMENT"
    BUSINESS_ACCOUNTS = "BUSINESS_ACCOUNTS"
    OTHER = "OTHER"


class DocumentStatus(StrEnum):
    RECEIVED = "RECEIVED"
    ACCEPTED = "ACCEPTED"
    REJECTED = "REJECTED"
    EXPIRED = "EXPIRED"


@dataclass(frozen=True, slots=True)
class DocumentRequirement:
    document_type: DocumentType
    title: str
    required: bool
    allowed_extensions: frozenset[str]
    maximum_size_bytes: int
    recency_days: int | None = None


@dataclass(frozen=True, slots=True)
class DocumentMetadata:
    document_id: UUID
    application_id: UUID
    document_type: DocumentType
    file_name: str
    content_type: str
    size_bytes: int
    storage_reference: str
    uploaded_at: datetime
    statement_date: date | None
    status: DocumentStatus
    reviewed_by: str | None = None
    review_note: str | None = None


@dataclass(frozen=True, slots=True)
class ChecklistItem:
    requirement: DocumentRequirement
    received_count: int
    accepted_count: int
    missing: bool
    latest_status: DocumentStatus | None


@dataclass(frozen=True, slots=True)
class ChecklistSummary:
    application_id: UUID
    items: tuple[ChecklistItem, ...]
    all_required_received: bool
    all_required_accepted: bool
    outstanding_types: tuple[DocumentType, ...]


DEFAULT_MAXIMUM_DOCUMENT_SIZE = 10 * 1024 * 1024
ALLOWED_PDF_IMAGE_EXTENSIONS = frozenset({".pdf", ".jpg", ".jpeg", ".png"})
ALLOWED_SPREADSHEET_EXTENSIONS = frozenset({".pdf", ".csv", ".xlsx"})


def build_requirements(
    purpose: LoanPurpose,
    employment: EmploymentStatus,
    amount_minor: int,
) -> tuple[DocumentRequirement, ...]:
    if amount_minor <= 0:
        raise ValueError("Loan amount must be positive")
    requirements = [
        DocumentRequirement(
            DocumentType.IDENTITY,
            "Government-issued identity document",
            True,
            ALLOWED_PDF_IMAGE_EXTENSIONS,
            DEFAULT_MAXIMUM_DOCUMENT_SIZE,
            1_825,
        ),
        DocumentRequirement(
            DocumentType.ADDRESS,
            "Proof of residential address",
            True,
            ALLOWED_PDF_IMAGE_EXTENSIONS,
            DEFAULT_MAXIMUM_DOCUMENT_SIZE,
            180,
        ),
    ]
    if employment in {EmploymentStatus.FULL_TIME, EmploymentStatus.PART_TIME}:
        requirements.append(
            DocumentRequirement(
                DocumentType.PAYSLIP,
                "Recent proof of earnings",
                True,
                ALLOWED_PDF_IMAGE_EXTENSIONS,
                DEFAULT_MAXIMUM_DOCUMENT_SIZE,
                120,
            )
        )
    elif employment == EmploymentStatus.SELF_EMPLOYED:
        requirements.append(
            DocumentRequirement(
                DocumentType.TAX_RETURN,
                "Recent filed tax return",
                True,
                ALLOWED_PDF_IMAGE_EXTENSIONS,
                DEFAULT_MAXIMUM_DOCUMENT_SIZE,
                730,
            )
        )
        requirements.append(
            DocumentRequirement(
                DocumentType.BUSINESS_ACCOUNTS,
                "Business accounts summary",
                True,
                ALLOWED_SPREADSHEET_EXTENSIONS,
                DEFAULT_MAXIMUM_DOCUMENT_SIZE,
                730,
            )
        )
    if amount_minor >= 5_000_000:
        requirements.append(
            DocumentRequirement(
                DocumentType.BANK_STATEMENT,
                "Recent account statement",
                True,
                ALLOWED_PDF_IMAGE_EXTENSIONS,
                DEFAULT_MAXIMUM_DOCUMENT_SIZE,
                120,
            )
        )
    if purpose == LoanPurpose.SMALL_BUSINESS:
        requirements.append(
            DocumentRequirement(
                DocumentType.BUSINESS_ACCOUNTS,
                "Business cash-flow evidence",
                True,
                ALLOWED_SPREADSHEET_EXTENSIONS,
                DEFAULT_MAXIMUM_DOCUMENT_SIZE,
                730,
            )
        )
    return tuple(requirements)


class DocumentChecklist:
    def __init__(
        self,
        application_id: UUID,
        requirements: tuple[DocumentRequirement, ...],
    ) -> None:
        if not requirements:
            raise ValueError("At least one document requirement is required")
        self._application_id = application_id
        self._requirements = {item.document_type: item for item in requirements}
        self._documents: dict[UUID, DocumentMetadata] = {}
        self._lock = RLock()

    def add(
        self,
        document_type: DocumentType,
        file_name: str,
        content_type: str,
        size_bytes: int,
        storage_reference: str,
        uploaded_at: datetime,
        statement_date: date | None = None,
    ) -> DocumentMetadata:
        with self._lock:
            requirement = self._requirements.get(document_type)
            if requirement is None:
                raise ValueError("Document type is not requested for this application")
            validate_document_metadata(
                requirement,
                file_name,
                content_type,
                size_bytes,
                storage_reference,
                uploaded_at,
                statement_date,
            )
            document = DocumentMetadata(
                document_id=uuid4(),
                application_id=self._application_id,
                document_type=document_type,
                file_name=PurePath(file_name).name,
                content_type=content_type.lower(),
                size_bytes=size_bytes,
                storage_reference=storage_reference,
                uploaded_at=uploaded_at.astimezone(timezone.utc),
                statement_date=statement_date,
                status=DocumentStatus.RECEIVED,
            )
            self._documents[document.document_id] = document
            return document

    def review(
        self,
        document_id: UUID,
        reviewer: str,
        accepted: bool,
        note: str,
    ) -> DocumentMetadata:
        if not reviewer.strip() or len(reviewer) > 120:
            raise ValueError("Reviewer identifier must contain 1-120 characters")
        if not note.strip() or len(note) > 500:
            raise ValueError("Review note must contain 1-500 characters")
        with self._lock:
            document = self._documents.get(document_id)
            if document is None:
                raise LookupError("Document does not exist")
            if document.status != DocumentStatus.RECEIVED:
                raise ValueError("Only received documents can be reviewed")
            reviewed = replace(
                document,
                status=DocumentStatus.ACCEPTED if accepted else DocumentStatus.REJECTED,
                reviewed_by=reviewer.strip(),
                review_note=note.strip(),
            )
            self._documents[document_id] = reviewed
            return reviewed

    def expire_old(self, today: date) -> int:
        expired = 0
        with self._lock:
            for document_id, document in tuple(self._documents.items()):
                requirement = self._requirements[document.document_type]
                if (
                    requirement.recency_days is None
                    or document.statement_date is None
                    or document.status != DocumentStatus.ACCEPTED
                ):
                    continue
                if document.statement_date < today - timedelta(days=requirement.recency_days):
                    self._documents[document_id] = DocumentMetadata(
                        document_id=document.document_id,
                        application_id=document.application_id,
                        document_type=document.document_type,
                        file_name=document.file_name,
                        content_type=document.content_type,
                        size_bytes=document.size_bytes,
                        storage_reference=document.storage_reference,
                        uploaded_at=document.uploaded_at,
                        statement_date=document.statement_date,
                        status=DocumentStatus.EXPIRED,
                        reviewed_by=document.reviewed_by,
                        review_note="Document exceeded its recency window.",
                    )
                    expired += 1
        return expired

    def summary(self) -> ChecklistSummary:
        with self._lock:
            items: list[ChecklistItem] = []
            outstanding: list[DocumentType] = []
            for requirement in self._requirements.values():
                matching = [
                    item for item in self._documents.values()
                    if item.document_type == requirement.document_type
                ]
                accepted = [item for item in matching if item.status == DocumentStatus.ACCEPTED]
                missing = requirement.required and not matching
                if requirement.required and not accepted:
                    outstanding.append(requirement.document_type)
                latest = max(matching, key=lambda item: item.uploaded_at) if matching else None
                items.append(
                    ChecklistItem(
                        requirement=requirement,
                        received_count=len(matching),
                        accepted_count=len(accepted),
                        missing=missing,
                        latest_status=latest.status if latest else None,
                    )
                )
            required_items = [item for item in items if item.requirement.required]
            return ChecklistSummary(
                application_id=self._application_id,
                items=tuple(items),
                all_required_received=all(item.received_count > 0 for item in required_items),
                all_required_accepted=all(item.accepted_count > 0 for item in required_items),
                outstanding_types=tuple(outstanding),
            )

    def list_documents(self) -> tuple[DocumentMetadata, ...]:
        with self._lock:
            return tuple(sorted(self._documents.values(), key=lambda item: item.uploaded_at))


def validate_document_metadata(
    requirement: DocumentRequirement,
    file_name: str,
    content_type: str,
    size_bytes: int,
    storage_reference: str,
    uploaded_at: datetime,
    statement_date: date | None,
) -> None:
    normalized_name = PurePath(file_name).name
    if not normalized_name or len(normalized_name) > 160 or normalized_name in {".", ".."}:
        raise ValueError("File name is invalid")
    extension = PurePath(normalized_name).suffix.lower()
    if extension not in requirement.allowed_extensions:
        raise ValueError("File extension is not allowed for this document type")
    expected_content_type = {
        ".pdf": "application/pdf",
        ".jpg": "image/jpeg",
        ".jpeg": "image/jpeg",
        ".png": "image/png",
        ".csv": "text/csv",
        ".xlsx": "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
    }.get(extension)
    if expected_content_type != content_type:
        raise ValueError("Content type does not match the file extension")
    if size_bytes <= 0 or size_bytes > requirement.maximum_size_bytes:
        raise ValueError("Document size is outside the permitted range")
    if content_type not in {"application/pdf", "image/jpeg", "image/png", "text/csv",
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet"}:
        raise ValueError("Content type is not supported")
    if not storage_reference.startswith("vault://") or len(storage_reference) > 256:
        raise ValueError("Document storage must use the protected vault reference scheme")
    if uploaded_at.tzinfo is None:
        raise ValueError("Upload timestamp must include a timezone")
    if requirement.recency_days is not None and statement_date is None:
        raise ValueError("A document date is required to evaluate recency")
    if statement_date and statement_date > uploaded_at.date():
        raise ValueError("Document date cannot be later than its upload date")

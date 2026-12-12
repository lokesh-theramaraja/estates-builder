# Eligibility and Claims Exchange

## About Repo
- **Application:** `eligibility_and_claims_exchange` (`APP-913`) on the `healthcare` platform.
- **Lines of code:** 36 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 4.39 KiB (4,491 bytes; application directory footprint).
- **File types:** `.270`, `.271`, `.276`, `.277`, `.278`, `.810`, `.md`.
- **PII/PCI/other sensitive data:** Member identifiers, eligibility, claims, referral, and provider-billing details are protected health information; restrict access and audit exchange.

## Business

The exchange prepares X12 eligibility, claim-status, referral-authorization, and provider-billing transactions for partner routing. This application is owned by Meridian Group's Healthcare and Life Sciences team and supports **Eligibility, claim-status, referral, and billing exchange**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** Every outbound interchange uses assigned identifiers, a matching control envelope, and transaction-specific required segments.

## Technical

- **Stack:** ASC X12 transaction-set examples.
- **Shape:** A small workflow application with a validation boundary, decision logic, and platform-specific interface/deployment artifacts.
- **Reliability:** Correlation identifiers accompany handoffs; invalid requests are rejected before state changes; retries are bounded where asynchronous integration is configured.
- **Security:** Apply least privilege, protect secrets outside source control, audit status changes, and protect personal and financial data in lower environments.

## ER

```mermaid
erDiagram
    WORK_ITEM ||--o{ WORK_DECISION : receives
    WORK_ITEM ||--o{ AUDIT_EVENT : emits
    WORK_ITEM {
        string reference PK
        string status
        datetime updated_at
    }
    WORK_DECISION {
        string decision_id PK
        string reference FK
        string outcome
    }
    AUDIT_EVENT {
        string event_id PK
        string reference FK
        string correlation_id
    }
```

## Code Objects

The `eligibility_and_claims_exchange` workflow assets implement request validation, eligibility checks, and operational configuration using ASC X12 transaction-set examples. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Eligibility and Claims Exchange]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

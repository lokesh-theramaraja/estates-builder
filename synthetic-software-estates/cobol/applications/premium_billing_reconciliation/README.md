# Premium Billing Reconciliation

## About Repo
- **Application:** `premium_billing_reconciliation` (`APP-906`) on the `cobol` platform.
- **Lines of code:** 38 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 4.33 KiB (4,430 bytes; application directory footprint).
- **File types:** `.cbl`, `.cob`, `.copy`, `.cpy`, `.md`, `.pco`.
- **PII/PCI/other sensitive data:** Policy identifiers, premium amounts, and billing adjustments are confidential financial data; restrict access to billing operations.

## Business

The nightly billing job validates premium remittances, applies policy allocations, and reports unmatched amounts for review. This application is owned by Meridian Group's Insurance and Risk Management team and supports **Daily premium allocation**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** A payment is allocated only when its policy is active, currency matches, and the remittance amount is positive.

## Technical

- **Stack:** COBOL, copybooks, batch processing.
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

The `premium_billing_reconciliation` workflow assets implement request validation, eligibility checks, and operational configuration using COBOL, copybooks, batch processing. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Premium Billing Reconciliation]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

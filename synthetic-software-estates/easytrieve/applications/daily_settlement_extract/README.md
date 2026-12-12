# Daily Settlement Extract

## About Repo
- **Application:** `daily_settlement_extract` (`APP-909`) on the `easytrieve` platform.
- **Lines of code:** 14 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 3.27 KiB (3,353 bytes; application directory footprint).
- **File types:** `.ezt`, `.ezy`, `.md`.
- **PII/PCI/other sensitive data:** Settlement references, routing details, and payment amounts are confidential financial data; restrict access to reconciliation staff.

## Business

Operations extracts settled transactions by business date and reconciles record counts before downstream posting. This application is owned by Meridian Group's Banking and Financial Services team and supports **Settlement control extract**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** The extract is held when source and accepted record totals differ or the business date is outside the open ledger window.

## Technical

- **Stack:** Easytrieve Plus, sequential files.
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

The `daily_settlement_extract` workflow assets implement request validation, eligibility checks, and operational configuration using Easytrieve Plus, sequential files. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Daily Settlement Extract]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

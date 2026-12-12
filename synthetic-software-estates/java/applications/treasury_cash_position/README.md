# Treasury Cash Position

## About Repo
- **Application:** `treasury_cash_position` (`APP-917`) on the `java` platform.
- **Lines of code:** 12 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 3.54 KiB (3,622 bytes; application directory footprint).
- **File types:** `.java`, `.md`.
- **PII/PCI/other sensitive data:** Bank account references, cash balances, and forecast positions are confidential financial data; restrict access to treasury roles.

## Business

Treasury consolidates account balances and pending settlements into a dated liquidity position for review. This application is owned by Meridian Group's Banking and Financial Services team and supports **Daily cash position consolidation**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** Balances are consolidated only for accounts with a valid currency and an as-of timestamp inside the reporting window.

## Technical

- **Stack:** Java 21, domain services.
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

The `treasury_cash_position` workflow assets implement request validation, eligibility checks, and operational configuration using Java 21, domain services. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Treasury Cash Position]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

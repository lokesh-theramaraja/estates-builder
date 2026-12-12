# Demand Variance Review

## About Repo
- **Application:** `demand_variance_review` (`APP-924`) on the `notebook` platform.
- **Lines of code:** 40 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 3.92 KiB (4,009 bytes; application directory footprint).
- **File types:** `.ipynb`, `.md`.
- **PII/PCI/other sensitive data:** Demand forecasts, sales volumes, and inventory projections are confidential commercial data; restrict access to planning teams.

## Business

Analysts compare forecast and actual unit demand by product family and flag persistent bias for replenishment review. This application is owned by Meridian Group's Retail and E-commerce team and supports **Weekly demand variance analysis**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** A variance rate is reported only when the actual denominator is nonzero and the week has complete source data.

## Technical

- **Stack:** Jupyter, Python, pandas.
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

The `demand_variance_review` workflow assets implement request validation, eligibility checks, and operational configuration using Jupyter, Python, pandas. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Demand Variance Review]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

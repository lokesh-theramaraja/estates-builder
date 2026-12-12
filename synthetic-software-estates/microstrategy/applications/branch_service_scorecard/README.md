# Branch Service Scorecard

## About Repo
- **Application:** `branch_service_scorecard` (`APP-921`) on the `microstrategy` platform.
- **Lines of code:** 39 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 5.28 KiB (5,411 bytes; application directory footprint).
- **File types:** `.json`, `.md`, `.mstr`, `.mstrs`, `.prj`, `.sql`, `.xml`.
- **PII/PCI/other sensitive data:** Branch performance, customer service measures, and financial metrics are confidential business data; restrict access to authorized managers.

## Business

Analysts compare branch queue times, service completion, and survey response trends for the weekly operating review. This application is owned by Meridian Group's Banking and Financial Services team and supports **Branch service performance reporting**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** Scorecards suppress small cohorts and exclude incomplete branch-day observations from rate calculations.

## Technical

- **Stack:** MicroStrategy-style project descriptors, SQL.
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

The `branch_service_scorecard` workflow assets implement request validation, eligibility checks, and operational configuration using MicroStrategy-style project descriptors, SQL. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Branch Service Scorecard]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

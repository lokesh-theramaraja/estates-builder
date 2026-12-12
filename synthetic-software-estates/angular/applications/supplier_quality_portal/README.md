# Supplier Quality Portal

## About Repo
- **Application:** `supplier_quality_portal` (`APP-902`) on the `angular` platform.
- **Lines of code:** 29 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 4.52 KiB (4,625 bytes; application directory footprint).
- **File types:** `.html`, `.md`, `.scss`, `.ts`.
- **PII/PCI/other sensitive data:** Supplier contacts, inspection results, and nonconformance evidence are business-sensitive; restrict access to procurement and quality teams.

## Business

Supplier quality teams triage non-conformance reports, request corrective actions, and verify evidence before releasing a lot. This application is owned by Meridian Group's Manufacturing team and supports **Supplier corrective-action review**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** A lot remains on quality hold until every critical corrective action has an accepted evidence record.

## Technical

- **Stack:** Angular, TypeScript, SCSS.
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

The `supplier_quality_portal` workflow assets implement request validation, eligibility checks, and operational configuration using Angular, TypeScript, SCSS. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Supplier Quality Portal]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

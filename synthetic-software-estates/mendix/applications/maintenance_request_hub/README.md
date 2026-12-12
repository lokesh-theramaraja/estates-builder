# Maintenance Request Hub

## About Repo
- **Application:** `maintenance_request_hub` (`APP-920`) on the `mendix` platform.
- **Lines of code:** 36 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 5.37 KiB (5,499 bytes; application directory footprint).
- **File types:** `.md`, `.mda`, `.mpk`, `.mpr`, `.mxmodule`, `.mxsolution`, `.xml`.
- **PII/PCI/other sensitive data:** Requester identifiers, facility locations, and access requirements are operationally sensitive; restrict access to facilities staff.

## Business

Plant staff report asset issues, attach work context, and route priority requests to maintenance planners. This application is owned by Meridian Group's Manufacturing team and supports **Plant maintenance request triage**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** A safety-critical request is escalated immediately and cannot be downgraded without a supervisor decision.

## Technical

- **Stack:** Mendix model and package descriptors.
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

The `maintenance_request_hub` workflow assets implement request validation, eligibility checks, and operational configuration using Mendix model and package descriptors. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Maintenance Request Hub]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

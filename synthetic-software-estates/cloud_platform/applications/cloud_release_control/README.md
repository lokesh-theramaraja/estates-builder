# Cloud Release Control

## About Repo
- **Application:** `cloud_release_control` (`APP-905`) on the `cloud_platform` platform.
- **Lines of code:** 30 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 5.12 KiB (5,248 bytes; application directory footprint).
- **File types:** `.am`, `.apm`, `.app`, `.cmp`, `.component`, `.md`.
- **PII/PCI/other sensitive data:** Deployment topology, service endpoints, and release approvals are security-sensitive; keep credentials in a managed secret store.

## Business

Platform operators review an application release against service ownership, environment policy, and change-window metadata. This application is owned by Meridian Group's Enterprise Platform Engineering team and supports **Governed cloud release approval**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** Production promotion requires an approved change record and a passing readiness assessment for the target region.

## Technical

- **Stack:** Cloud application descriptors, component metadata.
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

The `cloud_release_control` workflow assets implement request validation, eligibility checks, and operational configuration using Cloud application descriptors, component metadata. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Cloud Release Control]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

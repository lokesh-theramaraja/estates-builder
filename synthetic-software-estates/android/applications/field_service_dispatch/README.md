# Field Service Dispatch

## About Repo
- **Application:** `field_service_dispatch` (`APP-901`) on the `android` platform.
- **Lines of code:** 33 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 5.08 KiB (5,203 bytes; application directory footprint).
- **File types:** `.java`, `.kt`, `.kts`, `.md`, `.xml`.
- **PII/PCI/other sensitive data:** Technician identifiers, service addresses, and work-order notes are operationally sensitive; restrict access to dispatch staff and audit updates.

## Business

A technician accepts a service stop, records arrival, and closes it only after required inspection steps are complete. This application is owned by Meridian Group's Logistics and Supply Chain team and supports **Technician mobile dispatch**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** A stop cannot be closed until its assigned technician has acknowledged the work order and recorded a completion code.

## Technical

- **Stack:** Java, Kotlin, Android SDK.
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

The `field_service_dispatch` workflow assets implement request validation, eligibility checks, and operational configuration using Java, Kotlin, Android SDK. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Field Service Dispatch]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

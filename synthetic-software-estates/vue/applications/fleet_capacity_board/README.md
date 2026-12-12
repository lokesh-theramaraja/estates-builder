# Fleet Capacity Board

## About Repo
- **Application:** `fleet_capacity_board` (`APP-935`) on the `vue` platform.
- **Lines of code:** 18 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 3.57 KiB (3,657 bytes; application directory footprint).
- **File types:** `.md`, `.vue`.
- **PII/PCI/other sensitive data:** Driver identifiers, vehicle locations, and dispatch status are personal and operationally sensitive; restrict access to fleet operations.

## Business

Dispatchers review vehicle capacity by depot and shift, then reserve a suitable vehicle for a planned route. This application is owned by Meridian Group's Logistics and Supply Chain team and supports **Dispatch capacity planning**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** A route cannot be assigned when its load exceeds the vehicle's safe capacity or the vehicle is already reserved.

## Technical

- **Stack:** Vue 3, Composition API.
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

The `fleet_capacity_board` workflow assets implement request validation, eligibility checks, and operational configuration using Vue 3, Composition API. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Fleet Capacity Board]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

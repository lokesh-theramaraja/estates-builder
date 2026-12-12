# Member Visit Check-in

## About Repo
- **Application:** `member_visit_checkin` (`APP-916`) on the `ios` platform.
- **Lines of code:** 19 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 3.57 KiB (3,657 bytes; application directory footprint).
- **File types:** `.h`, `.m`, `.md`, `.swift`.
- **PII/PCI/other sensitive data:** Member identifiers, appointment times, and visit status are protected health information; restrict access to care teams and audit changes.

## Business

A clinic member checks in, confirms appointment details, and receives a queue token without exposing other patients' data. This application is owned by Meridian Group's Healthcare and Life Sciences team and supports **Clinic visit arrival**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** Check-in requires a matching appointment, consent confirmation, and a clinic-local arrival window.

## Technical

- **Stack:** Swift, Objective-C, UIKit.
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

The `member_visit_checkin` workflow assets implement request validation, eligibility checks, and operational configuration using Swift, Objective-C, UIKit. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Member Visit Check-in]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

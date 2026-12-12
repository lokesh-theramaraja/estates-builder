# Claims Intake Workflow

## About Repo
- **Application:** `claims_intake_workflow` (`APP-903`) on the `appian` platform.
- **Lines of code:** 30 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 4.56 KiB (4,671 bytes; application directory footprint).
- **File types:** `.appian`, `.md`, `.rule`, `.sail`, `.xml`, `.xsd`.
- **PII/PCI/other sensitive data:** Claimant identifiers, incident details, and submitted evidence are sensitive personal information; restrict access to authorized claims staff.

## Business

Claims staff capture a first notice, route it by severity, and request missing evidence before an adjuster assignment. This application is owned by Meridian Group's Insurance and Risk Management team and supports **First notice of loss**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** High-severity claims are routed to a licensed adjuster and cannot enter assessment with missing loss date or policy reference.

## Technical

- **Stack:** Appian low-code process model, SAIL, XML.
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

The `claims_intake_workflow` workflow assets implement request validation, eligibility checks, and operational configuration using Appian low-code process model, SAIL, XML. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Claims Intake Workflow]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

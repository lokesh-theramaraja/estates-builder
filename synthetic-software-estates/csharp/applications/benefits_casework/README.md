# Benefits Casework

## About Repo
- **Application:** `benefits_casework` (`APP-904`) on the `csharp` platform.
- **Lines of code:** 27 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 3.97 KiB (4,062 bytes; application directory footprint).
- **File types:** `.asax`, `.ascx`, `.ashx`, `.asmx`, `.md`.
- **PII/PCI/other sensitive data:** Applicant identifiers, household details, and eligibility evidence are sensitive personal information; restrict access to authorized caseworkers.

## Business

HR caseworkers review employee benefit changes, validate effective dates, and publish a decision to the employee portal. This application is owned by Meridian Group's Human Resources team and supports **Employee benefit-change request**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** A benefit change must be effective on or after the current open enrollment window and have an eligible plan code.

## Technical

- **Stack:** C#, ASP.NET Web Forms.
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

The `benefits_casework` workflow assets implement request validation, eligibility checks, and operational configuration using C#, ASP.NET Web Forms. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Benefits Casework]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

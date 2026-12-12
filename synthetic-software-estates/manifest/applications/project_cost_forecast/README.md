# Project Cost Forecast

## About Repo
- **Application:** `project_cost_forecast` (`APP-919`) on the `manifest` platform.
- **Lines of code:** 12 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 3.55 KiB (3,640 bytes; application directory footprint).
- **File types:** `.csproj`, `.fsproj`, `.md`, `.vbproj`.
- **PII/PCI/other sensitive data:** Employee identifiers, labor allocations, and forecast costs are confidential workforce and financial data; restrict access to project finance.

## Business

A small .NET solution builds approved labor forecasts from project assignments and rate-card inputs. This application is owned by Meridian Group's Enterprise Resource Planning team and supports **Project labor forecast compilation**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** Forecast lines are rejected when assignment dates fall outside the project or rate-card validity period.

## Technical

- **Stack:** .NET SDK project manifests, C#, F#, VB.NET.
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

The `project_cost_forecast` workflow assets implement request validation, eligibility checks, and operational configuration using .NET SDK project manifests, C#, F#, VB.NET. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Project Cost Forecast]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

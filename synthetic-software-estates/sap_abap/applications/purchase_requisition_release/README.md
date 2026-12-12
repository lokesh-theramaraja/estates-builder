# Purchase Requisition Release

## About Repo
- **Application:** `purchase_requisition_release` (`APP-930`) on the `sap_abap` platform.
- **Lines of code:** 7 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 3.11 KiB (3,189 bytes; application directory footprint).
- **File types:** `.abap`, `.md`.
- **PII/PCI/other sensitive data:** Employee and supplier identifiers, purchase details, and pricing are confidential procurement data; restrict access to authorized approvers.

## Business

A buyer validates requisition account assignment and routes release according to amount and cost-center ownership. This application is owned by Meridian Group's Procurement team and supports **Purchase requisition approval release**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** A requisition above the local approval threshold requires a second release by a distinct approver.

## Technical

- **Stack:** ABAP, SAP procurement workflow.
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

The `purchase_requisition_release` workflow assets implement request validation, eligibility checks, and operational configuration using ABAP, SAP procurement workflow. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Purchase Requisition Release]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

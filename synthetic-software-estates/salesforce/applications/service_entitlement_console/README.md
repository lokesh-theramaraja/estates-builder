# Service Entitlement Console

## About Repo
- **Application:** `service_entitlement_console` (`APP-929`) on the `salesforce` platform.
- **Lines of code:** 35 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 4.61 KiB (4,720 bytes; application directory footprint).
- **File types:** `.cls`, `.md`, `.page`, `.trigger`, `.xml`.
- **PII/PCI/other sensitive data:** Customer identifiers, service history, and entitlement details are confidential customer data; restrict access to authorized service staff.

## Business

A support agent checks service entitlement, captures a case note, and routes unresolved incidents by product tier. This application is owned by Meridian Group's Customer Relationship Management team and supports **Customer support entitlement lookup**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** Entitlement is evaluated from the active service contract at case-open time and changes are audit logged.

## Technical

- **Stack:** Apex, Visualforce, Salesforce metadata.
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

The `service_entitlement_console` workflow assets implement request validation, eligibility checks, and operational configuration using Apex, Visualforce, Salesforce metadata. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Service Entitlement Console]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

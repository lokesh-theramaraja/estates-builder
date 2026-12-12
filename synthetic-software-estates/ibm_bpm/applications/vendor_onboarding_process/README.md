# Vendor Onboarding Process

## About Repo
- **Application:** `vendor_onboarding_process` (`APP-915`) on the `ibm_bpm` platform.
- **Lines of code:** 52 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 5.78 KiB (5,919 bytes; application directory footprint).
- **File types:** `.bpmn`, `.bpmn2`, `.json`, `.md`, `.twx`, `.xml`, `.xpdl`.
- **PII/PCI/other sensitive data:** Supplier legal identifiers, beneficial-owner details, and bank-remittance instructions are confidential vendor data; restrict access to authorized approvers.

## Business

The process gathers tax, banking, and risk attestations, then routes approval according to vendor spend tier. This application is owned by Meridian Group's Procurement team and supports **Vendor onboarding and approval**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** A vendor cannot be activated until sanctions screening and dual approval are recorded.

## Technical

- **Stack:** IBM BPM process models, BPMN, XPDL.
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

The `vendor_onboarding_process` workflow assets implement request validation, eligibility checks, and operational configuration using IBM BPM process models, BPMN, XPDL. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Vendor Onboarding Process]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

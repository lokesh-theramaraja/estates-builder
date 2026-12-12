# Regional Event Ingestion

## About Repo
- **Application:** `regional_event_ingestion` (`APP-933`) on the `terraform` platform.
- **Lines of code:** 42 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 4.00 KiB (4,099 bytes; application directory footprint).
- **File types:** `.hcl`, `.md`, `.tf`, `.tf.json`, `.tftpl`, `.tfvars`.
- **PII/PCI/other sensitive data:** Cloud topology, event endpoints, and deployment settings are security-sensitive; store credentials only in managed secret services.

## Business

Infrastructure provisions a private event-ingestion endpoint, encrypted queue, and least-privilege writer identity per region. This application is owned by Meridian Group's Enterprise Platform Engineering team and supports **Regional event-ingestion infrastructure**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** A deployment is rejected when encryption, private ingress, or the required ownership labels are absent.

## Technical

- **Stack:** Terraform, HCL, cloud-neutral infrastructure patterns.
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

The `regional_event_ingestion` workflow assets implement request validation, eligibility checks, and operational configuration using Terraform, HCL, cloud-neutral infrastructure patterns. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Regional Event Ingestion]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

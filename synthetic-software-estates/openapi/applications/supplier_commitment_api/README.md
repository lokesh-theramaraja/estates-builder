# Supplier Commitment API

## About Repo
- **Application:** `supplier_commitment_api` (`APP-925`) on the `openapi` platform.
- **Lines of code:** 87 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 5.17 KiB (5,290 bytes; application directory footprint).
- **File types:** `.json`, `.md`, `.yaml`, `.yml`.
- **PII/PCI/other sensitive data:** Supplier identifiers, contractual quantities, and delivery commitments are confidential commercial data; restrict access to procurement roles.

## Business

Suppliers submit revised shipment commitments and procurement teams query the latest accepted date by purchase order. This application is owned by Meridian Group's Manufacturing team and supports **Supplier delivery commitment updates**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** A commitment update must reference an open purchase-order line and cannot predate the original order date.

## Technical

- **Stack:** OpenAPI 3.1, JSON, YAML.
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

The `supplier_commitment_api` workflow assets implement request validation, eligibility checks, and operational configuration using OpenAPI 3.1, JSON, YAML. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Supplier Commitment API]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

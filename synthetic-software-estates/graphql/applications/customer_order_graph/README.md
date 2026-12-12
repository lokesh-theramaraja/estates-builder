# Customer Order Graph

## About Repo
- **Application:** `customer_order_graph` (`APP-912`) on the `graphql` platform.
- **Lines of code:** 19 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 3.30 KiB (3,384 bytes; application directory footprint).
- **File types:** `.gql`, `.graphql`, `.md`.
- **PII/PCI/other sensitive data:** Customer identifiers, order history, and delivery addresses are personal and commercially sensitive; apply role-based access and audit reads.

## Business

Support agents query an order's fulfillment timeline and request a trace when carrier milestones are stale. This application is owned by Meridian Group's Retail and E-commerce team and supports **Order status query and support action**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** Only the owning customer or an authorized support role may access order-level delivery details.

## Technical

- **Stack:** GraphQL schema and operation documents.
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

The `customer_order_graph` workflow assets implement request validation, eligibility checks, and operational configuration using GraphQL schema and operation documents. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Customer Order Graph]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

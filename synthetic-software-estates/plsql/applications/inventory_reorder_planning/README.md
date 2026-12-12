# Inventory Reorder Planning

## About Repo
- **Application:** `inventory_reorder_planning` (`APP-927`) on the `plsql` platform.
- **Lines of code:** 41 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 4.80 KiB (4,918 bytes; application directory footprint).
- **File types:** `.md`, `.pgsql`, `.pkb`, `.pks`, `.pls`, `.psql`, `.sql`, `.xml`.
- **PII/PCI/other sensitive data:** Inventory positions, supplier pricing, and reorder thresholds are confidential commercial data; restrict access to inventory and procurement roles.

## Business

The database package calculates reorder proposals from on-hand stock, open purchase orders, and lead-time demand. This application is owned by Meridian Group's Logistics and Supply Chain team and supports **Reorder recommendation generation**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** A proposal is emitted only when projected stock falls below the item reorder point and the supplier is active.

## Technical

- **Stack:** Oracle PL/SQL, PostgreSQL comparison queries.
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

The `inventory_reorder_planning` workflow assets implement request validation, eligibility checks, and operational configuration using Oracle PL/SQL, PostgreSQL comparison queries. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Inventory Reorder Planning]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

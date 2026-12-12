# Fraud Dispute Casework

## About Repo
- **Application:** `fraud_dispute_casework` (`APP-926`) on the `pega` platform.
- **Lines of code:** 22 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 4.86 KiB (4,976 bytes; application directory footprint).
- **File types:** `.json`, `.md`, `.prxml`, `.xml`, `.zip`.
- **PII/PCI/other sensitive data:** Cardholder references, transaction history, and dispute evidence are sensitive financial data; restrict access to authorized dispute and fraud teams.

## Business

Caseworkers collect a dispute reason, validate transaction evidence, and route provisional-credit review to an authorized queue. This application is owned by Meridian Group's Banking and Financial Services team and supports **Card transaction dispute intake**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** A provisional credit is not recommended before transaction ownership and the dispute-window rule are confirmed.

## Technical

- **Stack:** Pega-style case rule descriptors and export package.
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

The `fraud_dispute_casework` workflow assets implement request validation, eligibility checks, and operational configuration using Pega-style case rule descriptors and export package. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Fraud Dispute Casework]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

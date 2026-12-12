# Ledger Control Totals

## About Repo
- **Application:** `ledger_control_totals` (`APP-914`) on the `hlasm` platform.
- **Lines of code:** 37 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 3.64 KiB (3,731 bytes; application directory footprint).
- **File types:** `.asm`, `.mac`, `.md`, `.s`.
- **PII/PCI/other sensitive data:** Ledger account references and control totals are confidential financial data; restrict access to finance operations.

## Business

A batch routine totals signed ledger postings by currency and emits a control record for reconciliation. This application is owned by Meridian Group's Banking and Financial Services team and supports **Mainframe ledger control totals**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** A batch is marked balanced only when debit and credit totals match at currency precision.

## Technical

- **Stack:** IBM High Level Assembler, macro library.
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

The `ledger_control_totals` workflow assets implement request validation, eligibility checks, and operational configuration using IBM High Level Assembler, macro library. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Ledger Control Totals]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

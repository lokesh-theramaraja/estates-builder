# Invoice Exception Reconciliation

## About Repo
- **Application:** `invoice_exception_reconciliation` (`APP-934`) on the `uipath` platform.
- **Lines of code:** 26 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 4.51 KiB (4,620 bytes; application directory footprint).
- **File types:** `.config`, `.json`, `.md`, `.xaml`.
- **PII/PCI/other sensitive data:** Supplier identifiers, tax references, remittance details, and invoice amounts are confidential financial data; restrict access to accounts payable.

## Business

The attended robot compares invoice header totals to purchase-order receipts and queues mismatches for a human reviewer. This application is owned by Meridian Group's Finance and Procurement team and supports **Invoice exception reconciliation robot**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** The robot does not approve or post an invoice when a line amount, supplier identifier, or receiving quantity is inconsistent.

## Technical

- **Stack:** UiPath workflow, XAML, JSON configuration.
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

The `invoice_exception_reconciliation` workflow assets implement request validation, eligibility checks, and operational configuration using UiPath workflow, XAML, JSON configuration. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Invoice Exception Reconciliation]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

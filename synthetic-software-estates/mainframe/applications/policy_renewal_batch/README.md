# Policy Renewal Batch

## About Repo
- **Application:** `policy_renewal_batch` (`APP-918`) on the `mainframe` platform.
- **Lines of code:** 69 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 4.97 KiB (5,091 bytes; application directory footprint).
- **File types:** `.ams`, `.asm`, `.bms`, `.cbl`, `.cob`, `.copy`, `.md`.
- **PII/PCI/other sensitive data:** Policyholder identifiers, renewal terms, and premium amounts are confidential insurance and financial data; restrict access to underwriting staff.

## Business

A mainframe batch selects policies approaching renewal, validates coverage dates, and presents exception work through a terminal map. This application is owned by Meridian Group's Insurance and Risk Management team and supports **Policy renewal candidate selection**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** A renewal offer is generated only for an in-force policy with a non-expired risk review.

## Technical

- **Stack:** z/OS batch, COBOL, assembler, BMS.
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

The `policy_renewal_batch` workflow assets implement request validation, eligibility checks, and operational configuration using z/OS batch, COBOL, assembler, BMS. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Policy Renewal Batch]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

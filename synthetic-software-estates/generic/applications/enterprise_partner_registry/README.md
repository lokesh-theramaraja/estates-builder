# Enterprise Partner Registry

## About Repo
- **Application:** `enterprise_partner_registry` (`APP-910`) on the `generic` platform.
- **Lines of code:** 34 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 4.87 KiB (4,989 bytes; application directory footprint).
- **File types:** `.json`, `.md`, `.txt`, `.xml`, `.yaml`, `.yml`.
- **PII/PCI/other sensitive data:** Supplier legal identifiers, business contacts, and remittance references are confidential vendor data; restrict access to procurement and finance.

## Business

Operations records partner capabilities, supported regions, contact routing, and onboarding status in a portable registry. This application is owned by Meridian Group's Enterprise Operations team and supports **Partner onboarding**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** A partner is active only when its owner, supported region, and incident contact are present.

## Technical

- **Stack:** JSON, XML, YAML, plain-text configuration.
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

The `enterprise_partner_registry` workflow assets implement request validation, eligibility checks, and operational configuration using JSON, XML, YAML, plain-text configuration. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Enterprise Partner Registry]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

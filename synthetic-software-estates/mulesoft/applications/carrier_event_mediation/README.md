# Carrier Event Mediation

## About Repo
- **Application:** `carrier_event_mediation` (`APP-922`) on the `mulesoft` platform.
- **Lines of code:** 62 production source and configuration LOC (nonblank, non-comment lines; README and binary package contents excluded).
- **Repo size:** 5.87 KiB (6,012 bytes; application directory footprint).
- **File types:** `.dwl`, `.json`, `.md`, `.mule`, `.properties`, `.raml`, `.xml`, `.yaml`, `.yml`.
- **PII/PCI/other sensitive data:** Shipment events, carrier identifiers, and delivery locations are commercially sensitive; restrict access to logistics integrations.

## Business

The integration normalizes carrier payloads, enriches them with shipment references, and publishes a canonical event. This application is owned by Meridian Group's Logistics and Supply Chain team and supports **Normalize carrier tracking events**. Primary users are the operational caseworker or service operator; secondary users are the team supervisor and integration analyst. It supports intake, validation, an auditable decision, and a controlled handoff to the next business role.

**Business rule:** Unmatched tracking references are quarantined with a correlation ID; transient partner errors are retried with bounded backoff.

## Technical

- **Stack:** Mule 4, DataWeave, RAML.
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

The `carrier_event_mediation` workflow assets implement request validation, eligibility checks, and operational configuration using Mule 4, DataWeave, RAML. Each required suffix is represented by a file with workflow-specific content; proprietary formats are described in the platform caveats where applicable.

## Enterprise Graph

```mermaid
flowchart LR
    User[Business operator] --> App[Carrier Event Mediation]
    App --> Identity[Enterprise Identity]
    App --> Events[Enterprise Event Backbone]
    Events --> Audit[Enterprise Audit and Reporting]
```

The identity, event, and audit nodes are enterprise integration boundaries, not additional applications in this platform folder. The workflow publishes accepted/rejected outcomes with a correlation key for downstream reconciliation.

# APP-703 — Operational Knowledge and Change Hub

## About Repo

- **Description:** Publishes governed runbooks and change records linked to incident, service and release ownership.
- **Lines of code:** 0 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 8.88 KiB (9,091 bytes; exact application directory footprint).
- **File types:** `.csv`, `.htm`, `.html`, `.md`.
- **PII/PCI/other sensitive data:** Operational topology and incident details are internal. No customer PII, credentials, or payment data are embedded.

## Business

Publishes governed runbooks and change records linked to incident, service and release ownership.

**Primary users:** service owners, change managers, and incident commanders. **Workflow:** Draft or revise a runbook; link it to an owned service and change; route it for peer approval; capture incident learning; schedule a review and publish searchable metadata.

## Technical

- Atlassian Confluence pages
- HTML macros
- REST integration
- PostgreSQL-backed service catalog

Markdown and HTML pages hold the operational knowledge; service, change, approval, and review metadata connect runbooks to the operating lifecycle.

## Functional Areas

- **1. Runbook lifecycle and approvals.**
- **2. Change impact links.**
- **3. Incident learning records.**
- **4. Search metadata and ownership.**

## ER

- `Service`
- `Runbook`
- `ChangeRecord`
- `IncidentReview`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `pages/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Operational Knowledge and Change Hub]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: SharePoint service requests] --> A
  A --> V[Downstream: Next.js supplier portal]
```


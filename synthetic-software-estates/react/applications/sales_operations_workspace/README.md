# APP-717 — Sales Operations Workspace

## About Repo

- **Description:** Gives account teams a governed view of pipeline, renewal health, handoff tasks and forecast commitments.
- **Lines of code:** 133 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 11.33 KiB (11,600 bytes; exact application directory footprint).
- **File types:** `.cjs`, `.csv`, `.js`, `.jsx`, `.md`, `.mjs`, `.ts`, `.tsx`.
- **PII/PCI/other sensitive data:** Business contact details and pipeline values are confidential. No consumer payment data is modeled.

## Business

Gives account teams a governed view of pipeline, renewal health, handoff tasks and forecast commitments.

**Primary users:** account executives, renewal managers, and sales operations analysts. **Workflow:** Maintain account and opportunity details; review renewal risk signals; submit and validate the period forecast; preserve activity and handoff history for management review.

## Technical

- React
- TypeScript
- Vite
- Node.js
- OIDC
- PostgreSQL API

React views present the account pipeline and forecast; TypeScript domain types validate opportunities, while JavaScript utilities calculate weighted pipeline and renewal indicators.

## Functional Areas

- **1. Account and opportunity workspace.**
- **2. Renewal risk indicators.**
- **3. Forecast submission and validation.**
- **4. Activity and handoff timeline.**

## ER

- `Account`
- `Opportunity`
- `Renewal`
- `ForecastSubmission`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `scripts/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Sales Operations Workspace]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: Confluence knowledge hub] --> A
  A --> V[Downstream: SharePoint service requests]
```


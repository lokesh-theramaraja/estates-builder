# APP-711 — Supplier Collaboration Portal

## About Repo

- **Description:** Lets approved suppliers confirm delivery windows, resolve invoice mismatches and track service commitments.
- **Lines of code:** 120 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 11.30 KiB (11,570 bytes; exact application directory footprint).
- **File types:** `.csv`, `.js`, `.jsx`, `.md`, `.ts`, `.tsx`.
- **PII/PCI/other sensitive data:** Supplier contacts and commercial terms are confidential business data; no personal consumer or card data is stored.

## Business

Lets approved suppliers confirm delivery windows, resolve invoice mismatches and track service commitments.

**Primary users:** supplier representatives, receiving coordinators, and accounts-payable analysts. **Workflow:** Authenticate the supplier organization; request or confirm a delivery slot; open an invoice discrepancy with supporting references; track resolution and receive status notifications.

## Technical

- Next.js
- React
- TypeScript
- PostgreSQL
- OIDC
- Docker

Typed TypeScript domain modules validate supplier invoice cases; the Next.js pages render supplier workflows, while JavaScript modules handle appointment and notification views.

## Functional Areas

- **1. Supplier identity and organization context.**
- **2. Delivery appointment workflow.**
- **3. Invoice discrepancy casework.**
- **4. Status notifications and audit.**

## ER

- `Supplier`
- `DeliverySlot`
- `InvoiceCase`
- `PortalUser`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `src/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Supplier Collaboration Portal]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: SAP CPI supplier integration] --> A
  A --> V[Downstream: JCL settlement reconciliation]
```


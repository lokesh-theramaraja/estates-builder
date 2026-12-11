# APP-718 — Manufacturing Work Order Fulfillment

## About Repo

- **Description:** Schedules and executes work orders with material reservations, operation reporting and lot traceability.
- **Lines of code:** 138 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 10.16 KiB (10,402 bytes; exact application directory footprint).
- **File types:** `.csv`, `.md`, `.rpg`, `.rpgle`, `.sqlrpgle`.
- **PII/PCI/other sensitive data:** Production schedules and supplier lot references are internal operational data. No personal or card data is modeled.

## Business

Schedules and executes work orders with material reservations, operation reporting and lot traceability.

**Primary users:** production schedulers, shop-floor operators, and quality inspectors. **Workflow:** Release an order after component availability checks; start and complete routed operations; record accepted yield and scrap; preserve lot traceability and mark the order ready for shipment.

## Technical

- IBM i RPGLE
- Db2 for i
- SQLRPGLE
- data queues
- CL deployment

RPG programs coordinate work-order release, operation reporting, inventory updates, and lot trace; SQLRPGLE objects provide database-backed inquiry and update paths.

## Functional Areas

- **1. Order release and component allocation.**
- **2. Operation start/complete.**
- **3. Yield and scrap accounting.**
- **4. Lot trace and shipment readiness.**

## ER

- `WorkOrder`
- `Operation`
- `MaterialLot`
- `Reservation`
- `ProductionReport`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `QRPGSRC/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Manufacturing Work Order Fulfillment]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: T-SQL warehouse allocation] --> A
  A --> V[Downstream: SAP CPI supplier integration]
```


# APP-722 — Distribution Inventory Allocation

## About Repo

- **Description:** Allocates available stock to confirmed demand while respecting lot quality, priority, safety stock and shipment cutoffs.
- **Lines of code:** 123 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 11.47 KiB (11,747 bytes; exact application directory footprint).
- **File types:** `.csv`, `.ddl`, `.dml`, `.fn`, `.md`, `.prc`, `.proc`, `.sp`, `.sql`.
- **PII/PCI/other sensitive data:** Inventory and supplier information is commercially sensitive; no customer identity or payment-card data is stored.

## Business

Allocates available stock to confirmed demand while respecting lot quality, priority, safety stock and shipment cutoffs.

**Primary users:** demand planners, warehouse supervisors, and inventory controllers. **Workflow:** Check released stock by warehouse and SKU; allocate eligible lots to a request under transaction locks; record the audit trail; generate picking work; reverse or reconcile allocations through controlled procedures.

## Technical

- SQL Server 2022
- T-SQL
- SQL Agent
- row-versioned transactions
- Azure Monitor

T-SQL schema, functions, and procedures calculate available-to-promise stock, serialize allocations, and record request-level audit events.

## Functional Areas

- **1. Inventory and reservation schema.**
- **2. ATP and priority allocation.**
- **3. Pick-wave generation.**
- **4. Shortage, reversal and audit.**

## ER

- `Warehouse`
- `Sku`
- `InventoryLot`
- `DemandLine`
- `Allocation`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `database/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Distribution Inventory Allocation]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: RPG work order fulfillment] --> A
  A --> V[Downstream: Python fleet forecasting]
```


# APP-723 — Purchase Order Exception Review

## About Repo

- **Description:** Reviews purchase-order variances, gathers approvals and exports controlled exception records from a departmental Access tool.
- **Lines of code:** 210 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 16.27 KiB (16,658 bytes; exact application directory footprint).
- **File types:** `.accdb`, `.bas`, `.cls`, `.csv`, `.frm`, `.md`, `.mdb`, `.vb`, `.vba`.
- **PII/PCI/other sensitive data:** Vendor contacts, procurement pricing, invoice details, and approval records are confidential business data; enforce least-privilege access.

## Business

Reviews purchase-order variances, gathers approvals and exports controlled exception records from a departmental Access tool.

**Primary users:** buyers, accounts-payable analysts, and procurement controllers. **Workflow:** Import purchase-order and invoice lines; compare price, quantity, and receipt evidence; assign mismatches to an owner; approve, hold, or return the exception; retain the decision audit.

## Technical

- Microsoft Access
- VBA
- ADO/DAO
- SQL Server linked tables
- signed macros

VBA modules and forms support exception intake and review; database artifacts hold purchase-order references, line comparisons, and decision history.

## Functional Areas

- **1. Import and duplicate detection.**
- **2. Tolerance and segregation checks.**
- **3. Reviewer queue and approval.**
- **4. Export, reconciliation and audit.**

## ER

- `PurchaseOrder`
- `InvoiceLine`
- `VarianceCase`
- `ReviewDecision`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- VBA modules and forms in `src/` and `interop/` handle exception intake, tolerance checks, review routing, and export. The `.accdb` and `.mdb` files in `database/` describe database objects and linked-table contracts.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Purchase Order Exception Review]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: Excel treasury forecast] --> A
  A --> V[Downstream: SAP CPI supplier integration]
```


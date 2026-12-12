# APP-707 — Supplier Settlement Reconciliation

## About Repo

- **Description:** Reconciles approved supplier invoices with remittance acknowledgements in a restartable z/OS batch cycle.
- **Lines of code:** 57 production source LOC (verified nonblank, non-comment lines across `.jcl`, `.ctl`, `.prc`, `.proc`, and test content excluded).
- **Repo size:** 8.41 KiB (8,611 bytes; exact application directory footprint).
- **File types:** `.ctl`, `.csv`, `.jcl`, `.md`, `.prc`, `.proc`.
- **PII/PCI/other sensitive data:** Supplier bank routing and invoice details are commercially sensitive; no real supplier identity or account data is present.

## Business

Reconciles approved supplier invoices with remittance acknowledgements in a restartable z/OS batch cycle.

**Primary users:** accounts-payable operators, batch-control analysts, and finance supervisors. **Workflow:** Validate the inbound supplier and remittance control totals; match invoices to payments; route variances to an exception extract; restart from a controlled checkpoint and archive reconciled output.

## Technical

- IBM z/OS JCL
- COBOL/DB2 batch programs
- GDG datasets
- enterprise scheduler

JCL job streams sequence inbound validation, matching, exception reporting, restart, and archive steps with explicit dataset and return-code controls.

## Functional Areas

- **1. Inbound control validation.**
- **2. Invoice-to-remittance matching.**
- **3. Exception extract and totals.**
- **4. Restart, purge and archive.**

## ER

- `SupplierInvoice`
- `Remittance`
- `MatchResult`
- `BatchControl`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `batch/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Supplier Settlement Reconciliation]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: SAP CPI supplier invoice integration] --> A
  A --> V[Downstream: T-SQL warehouse allocation]
```


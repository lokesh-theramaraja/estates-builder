# APP-714 — Intercompany Payment Clearing

## About Repo

- **Description:** Validates intercompany payment batches, applies ledger controls and emits balanced posting records.
- **Lines of code:** 80 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 8.72 KiB (8,926 bytes; exact application directory footprint).
- **File types:** `.csv`, `.inc`, `.md`, `.pl1`, `.pli`.
- **PII/PCI/other sensitive data:** Payment references and ledger positions are confidential financial data; no real account or card numbers are present.

## Business

Validates intercompany payment batches, applies ledger controls and emits balanced posting records.

**Primary users:** intercompany accountants, payment operators, and ledger controllers. **Workflow:** Read and validate each payment record; verify account, currency, and control totals; post balanced items; route unsupported or out-of-balance items to suspense; reconcile the batch and audit results.

## Technical

- IBM Enterprise PL/I
- z/OS
- Db2
- sequential datasets
- JCL

PL/I batch modules validate payment layouts and balancing rules, while include and linkage artifacts define shared record and posting interfaces.

## Functional Areas

- **1. Record layout and code tables.**
- **2. Payment batch validation.**
- **3. Currency and balancing rules.**
- **4. Posting and suspense reporting.**

## ER

- `PaymentInstruction`
- `LedgerAccount`
- `PostingBatch`
- `SuspenseItem`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `copybooks/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Intercompany Payment Clearing]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: IBM JCL settlement reconciliation] --> A
  A --> V[Downstream: T-SQL warehouse allocation]
```


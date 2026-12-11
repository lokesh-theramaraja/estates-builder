# APP-708 — Treasury Liquidity Forecast

## About Repo

- **Description:** Consolidates branch liquidity positions, committed flows, stress assumptions and funding thresholds.
- **Lines of code:** 0 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 12.61 KiB (12,908 bytes; exact application directory footprint).
- **File types:** `.csv`, `.md`, `.ods`, `.xls`, `.xlsb`, `.xlsm`, `.xlsx`.
- **PII/PCI/other sensitive data:** Treasury positions and funding needs are confidential; restrict workbook access and protect scenario assumptions and forecast outputs.

## Business

Consolidates branch liquidity positions, committed flows, stress assumptions and funding thresholds.

**Primary users:** treasury analysts, liquidity risk officers, and funding approvers. **Workflow:** Import branch positions and committed flows; reconcile source totals; run base and stress scenarios; review funding-limit variances; approve and publish the forecast.

## Technical

- Microsoft Excel
- Power Query
- VBA macro controls
- SharePoint publication

The workbooks organize position imports, scenario assumptions, limit checks, and approval outputs; CSV extracts provide controlled source and reconciliation data. The `.xls` and `.xlsb` files are human-readable worksheet descriptors for legacy export layouts.

## Functional Areas

- **1. Position import and reconciliation.**
- **2. Cash-flow forecast and scenarios.**
- **3. Limit and variance review.**
- **4. Approval and publication.**

## ER

- `CashPosition`
- `ForecastRun`
- `Scenario`
- `FundingLimit`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `data/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Treasury Liquidity Forecast]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: T-SQL warehouse allocation] --> A
  A --> V[Downstream: VBA purchase order review]
```


# APP-716 — Regional Fleet Demand Forecast

## About Repo

- **Description:** Forecasts vehicle and driver capacity by lane, shift and service promise while exposing uncertainty and overrides.
- **Lines of code:** 167 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 14.12 KiB (14,455 bytes; exact application directory footprint).
- **File types:** `.csv`, `.md`, `.pxd`, `.py`, `.pyw`, `.pyx`.
- **PII/PCI/other sensitive data:** Lane and shift capacity data is workforce-sensitive; aggregate forecasts should not expose direct driver identifiers.

## Business

Forecasts vehicle and driver capacity by lane, shift and service promise while exposing uncertainty and overrides.

**Primary users:** fleet planners, dispatch coordinators, and capacity managers. **Workflow:** Ingest lane demand and service events; validate and aggregate observations by shift; calculate capacity and forecast uncertainty; let planners record bounded overrides and compare them with the forecast run.

## Technical

- Python 3.12
- Standard Library
- Cython

Python validates and aggregates lane observations before producing a deterministic baseline and confidence range; Cython declarations define the numeric forecast boundary.

## Functional Areas

- **1. Demand and event ingestion.**
- **2. Feature and capacity preparation.**
- **3. Forecast and confidence estimation.**
- **4. Planner override and audit.**

## ER

- `Lane`
- `DemandSignal`
- `ForecastRun`
- `CapacityPlan`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `src/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Regional Fleet Demand Forecast]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: C++ signal quality gateway] --> A
  A --> V[Downstream: T-SQL warehouse allocation]
```


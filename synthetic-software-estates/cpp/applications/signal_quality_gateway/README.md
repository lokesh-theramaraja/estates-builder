# APP-701 — Signal Quality Gateway

## About Repo

- **Description:** Correlates edge-network telemetry and applies controlled routing decisions during congestion.
- **Lines of code:** 131 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 13.86 KiB (14,196 bytes; exact application directory footprint).
- **File types:** `.c++`, `.cc`, `.cpp`, `.csv`, `.cxx`, `.hh`, `.hpp`, `.hxx`, `.md`, `.txt`.
- **PII/PCI/other sensitive data:** Network topology and traffic measurements are commercially sensitive; no subscriber payloads or payment-card data are stored.

## Business

Correlates edge-network telemetry and applies controlled routing decisions during congestion.

**Primary users:** network operations engineers, capacity planners, and change approvers. **Workflow:** Ingest interval telemetry; reject malformed observations; hold sites that breach loss, latency, or capacity thresholds; publish approved reservations and replay an interval during incident review.

## Technical

- C++20
- CMake
- Standard Library
- Linux runtime

The C++ units separate telemetry normalization, policy checks, route-plan evaluation, and deterministic replay; shared headers define observation and route-plan contracts.

## Functional Areas

- **1. Telemetry intake and normalization.**
- **2. Quality scoring and policy evaluation.**
- **3. Route-plan publication.**
- **4. Replay and operational diagnostics.**

## ER

- `Site`
- `Observation`
- `RoutePlan`
- `PolicyRevision`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `src/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Signal Quality Gateway]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: Network provisioning and telemetry collectors] --> A
  A --> V[Downstream: Python fleet forecasting]
```


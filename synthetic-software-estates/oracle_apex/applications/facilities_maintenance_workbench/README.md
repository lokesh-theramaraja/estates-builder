# APP-712 — Facilities Maintenance Workbench

## About Repo

- **Description:** Coordinates asset maintenance requests, safety checks, work orders and contractor closeout.
- **Lines of code:** 108 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 10.95 KiB (11,209 bytes; exact application directory footprint).
- **File types:** `.apex`, `.cls`, `.csv`, `.md`, `.page`, `.trigger`.
- **PII/PCI/other sensitive data:** Site access and work-safety details are operationally sensitive. No employee health or payment-card data is modeled.

## Business

Coordinates asset maintenance requests, safety checks, work orders and contractor closeout.

**Primary users:** facilities coordinators, safety officers, and maintenance technicians. **Workflow:** Register a maintenance request; prioritize it against asset and safety rules; dispatch an authorized work order; record inspection, cost, and closeout evidence.

## Technical

- Oracle APEX
- PL/SQL
- Oracle Database
- ORDS
- OCI

APEX pages and application classes model request intake and work-order actions; triggers enforce asset and status rules, with XML metadata describing deployment.

## Functional Areas

- **1. Request intake and prioritization.**
- **2. Asset and safety validation.**
- **3. Work order dispatch.**
- **4. Inspection, cost and closeout.**

## ER

- `FacilityAsset`
- `MaintenanceRequest`
- `WorkOrder`
- `Inspection`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `apex/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Facilities Maintenance Workbench]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: SharePoint service requests] --> A
  A --> V[Downstream: Collateral registry]
```


# APP-702 — Secured Lending Collateral Registry

## About Repo

- **Description:** Maintains pledged asset evidence, valuations, lien priority and release controls for secured credit facilities.
- **Lines of code:** 0 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 13.17 KiB (13,482 bytes; exact application directory footprint).
- **File types:** `.csv`, `.doc`, `.docx`, `.drawio`, `.json`, `.md`, `.pdf`.
- **PII/PCI/other sensitive data:** Borrower identity and property ownership are sensitive financial PII; appraisal, lien, and facility data are confidential.

## Business

Maintains pledged asset evidence, valuations, lien priority and release controls for secured credit facilities.

**Primary users:** collateral analysts, credit officers, and loan servicers. **Workflow:** Register an asset against a secured facility; verify ownership and lien evidence; refresh valuation and haircut; review covenant exposure; authorize release only after the remaining facility balance is covered.

## Technical

- Document workflow
- JSON Schema
- PostgreSQL
- object storage
- REST

The CSV and JSON records carry asset and facility facts, while diagram, office, and PDF artifacts capture evidence, valuation review, lien controls, and release approval.

## Functional Areas

- **1. Asset onboarding and ownership evidence.**
- **2. Valuation and haircut review.**
- **3. Lien and covenant monitoring.**
- **4. Release authorization and audit.**

## ER

- `Facility`
- `CollateralAsset`
- `Valuation`
- `Lien`
- `ReleaseCase`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `data/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Secured Lending Collateral Registry]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: MS Word policy renewal] --> A
  A --> V[Downstream: Oracle APEX facilities maintenance]
```


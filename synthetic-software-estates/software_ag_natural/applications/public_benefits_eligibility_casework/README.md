# APP-710 — Public Benefits Eligibility Casework

## About Repo

- **Description:** Determines household benefit eligibility and maintains a reviewable case decision history.
- **Lines of code:** 63 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 7.86 KiB (8,050 bytes; exact application directory footprint).
- **File types:** `.csv`, `.md`, `.nat`, `.nsn`, `.nsp`, `.nss`.
- **PII/PCI/other sensitive data:** Applicant identity, household composition, income, and eligibility decisions are sensitive public-service PII; protect case-level data and restrict access by role.

## Business

Determines household benefit eligibility and maintains a reviewable case decision history.

**Primary users:** benefit caseworkers, eligibility reviewers, and program supervisors. **Workflow:** Open a household case; validate income, household size, and resource evidence; calculate eligibility against the program schedule; record a reasoned decision; issue renewal or review notices.

## Technical

- Software AG Natural
- Adabas
- batch and online transaction processing

Natural source objects apply household and resource thresholds and record decision reasons; separate data and screen artifacts support case entry and review.

## Functional Areas

- **1. Application intake and household checks.**
- **2. Income and asset assessment.**
- **3. Eligibility and entitlement calculation.**
- **4. Renewal, appeal and audit.**

## ER

- `Applicant`
- `HouseholdMember`
- `IncomeEvidence`
- `BenefitCase`
- `Decision`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `source/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Public Benefits Eligibility Casework]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: Document publishing] --> A
  A --> V[Downstream: IBM JCL settlement reconciliation]
```


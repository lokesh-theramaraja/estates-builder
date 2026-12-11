# APP-720 — Clinical Quality and Access Analytics

## About Repo

- **Description:** Measures referral access, wait-time distributions and service-line quality indicators for operational review.
- **Lines of code:** 41 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 7.13 KiB (7,300 bytes; exact application directory footprint).
- **File types:** `.csv`, `.md`, `.sas`.
- **PII/PCI/other sensitive data:** Health-derived cohort data is sensitive; suppress small cells and restrict row-level data to approved analysts.

## Business

Measures referral access, wait-time distributions and service-line quality indicators for operational review.

**Primary users:** quality analysts, access managers, and clinical governance reviewers. **Workflow:** Define a cohort and denominator; calculate wait-time and outcome measures; apply suppression and validation controls; review and release the governed quality output.

## Technical

- SAS 9.4 / Viya
- governed clinical extracts
- CAS or SAS Compute
- scheduled reporting

SAS programs derive cohort and access measures, apply disclosure suppression, and produce controlled review datasets and report outputs.

## Functional Areas

- **1. Cohort and denominator construction.**
- **2. Wait-time and outcome measures.**
- **3. Suppression and validation controls.**
- **4. Quality review output.**

## ER

- `ReferralFact`
- `ServiceLine`
- `MeasureDefinition`
- `QualitySnapshot`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `programs/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Clinical Quality and Access Analytics]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: PowerBuilder referral coordination] --> A
  A --> V[Downstream: Enterprise clinical warehouse]
```


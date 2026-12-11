# APP-724 — Policy Premium Billing

## About Repo

- **Description:** Calculates scheduled premiums, applies payment allocation rules and emits billing notices for active policy terms.
- **Lines of code:** 130 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 11.38 KiB (11,657 bytes; exact application directory footprint).
- **File types:** `.cbl`, `.cob`, `.copy`, `.cpy`, `.csv`, `.md`, `.pco`.
- **PII/PCI/other sensitive data:** Policyholder identifiers, coverage terms, billing amounts, and payment history are sensitive insurance and financial data.

## Business

Calculates scheduled premiums, applies payment allocation rules and emits billing notices for active policy terms.

**Primary users:** policy billing clerks, premium accountants, and billing supervisors. **Workflow:** Validate policy status and rating inputs; calculate installment premiums and fees; post due items to the billing ledger; reconcile control totals; reverse or hold records that fail validation.

## Technical

- Micro Focus Visual COBOL
- SQL Server
- batch scheduler
- transaction file interface

Visual COBOL programs separate premium calculation from billing posting; copybooks define policy and financial record layouts used by the batch flow.

## Functional Areas

- **1. Policy and rate record mapping.**
- **2. Premium calculation and proration.**
- **3. Payment allocation and arrears.**
- **4. Notice production and control totals.**

## ER

- `PolicyTerm`
- `Coverage`
- `PremiumSchedule`
- `Payment`
- `BillingNotice`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `src/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Policy Premium Billing]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: Guidewire claims administration] --> A
  A --> V[Downstream: PL/I intercompany payment clearing]
```


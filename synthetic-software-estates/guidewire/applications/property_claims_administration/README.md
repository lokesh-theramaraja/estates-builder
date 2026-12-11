# APP-706 — Property Claims Administration

## About Repo

- **Description:** Orchestrates claim lifecycle, coverage decisions, reserves, work assignment and settlement controls.
- **Lines of code:** 84 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 10.65 KiB (10,906 bytes; exact application directory footprint).
- **File types:** `.csv`, `.eti`, `.etx`, `.gradle`, `.gwf`, `.md`, `.pcf`.
- **PII/PCI/other sensitive data:** Claimant and loss information is sensitive insurance PII; payment instructions are modeled without real account numbers.

## Business

Orchestrates claim lifecycle, coverage decisions, reserves, work assignment and settlement controls.

**Primary users:** property adjusters, claims supervisors, and recovery specialists. **Workflow:** Record first notice and exposures; validate policy and loss facts; assign an adjuster within authority; document settlement; track salvage and recovery through closeout.

## Technical

- Guidewire ClaimCenter
- Gosu
- Gradle
- PostgreSQL
- Kafka

Guidewire entity and extension definitions describe claim data; PCF screens and workflow artifacts model adjuster intake, assignment, settlement, and recovery controls.

## Functional Areas

- **1. Claim and exposure model.**
- **2. FNOL workflow.**
- **3. Assignment and authority checks.**
- **4. Settlement and recovery.**

## ER

- `Claim`
- `Exposure`
- `PolicyPeriod`
- `Activity`
- `Payment`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `config/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Property Claims Administration]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: Gosu commercial claim triage] --> A
  A --> V[Downstream: PDF claims evidence package]
```


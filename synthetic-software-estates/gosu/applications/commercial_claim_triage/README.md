# APP-705 — Commercial Claim Triage

## About Repo

- **Description:** Routes commercial property claims using coverage, severity and evidence completeness rules.
- **Lines of code:** 120 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 11.54 KiB (11,812 bytes; exact application directory footprint).
- **File types:** `.csv`, `.gr`, `.grs`, `.gs`, `.gst`, `.gsx`, `.md`.
- **PII/PCI/other sensitive data:** Claimant identity and loss details are sensitive insurance PII. No live claim data is included.

## Business

Routes commercial property claims using coverage, severity and evidence completeness rules.

**Primary users:** claims intake adjusters, coverage specialists, and claim supervisors. **Workflow:** Validate a first notice of loss; confirm policy coverage on the loss date; check evidence and authority; route eligible claims to an adjuster; hold incomplete claims or escalate high-severity losses.

## Technical

- Gosu
- Guidewire domain services
- Gradle
- PostgreSQL
- Kafka

Gosu rules validate loss and policy facts, assess coverage and authority, calculate the initial reserve, and return a queue assignment or a reasoned hold.

## Functional Areas

- **1. Loss notice intake.**
- **2. Coverage and deductible assessment.**
- **3. Severity assignment.**
- **4. Adjuster queue and reserve review.**

## ER

- `Claim`
- `Policy`
- `Coverage`
- `EvidenceItem`
- `Reserve`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `src/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Commercial Claim Triage]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: Guidewire claim administration] --> A
  A --> V[Downstream: PDF claims evidence package]
```


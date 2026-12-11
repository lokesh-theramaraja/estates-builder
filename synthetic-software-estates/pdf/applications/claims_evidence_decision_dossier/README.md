# APP-713 — Claims Evidence and Decision Dossier

## About Repo

- **Description:** Assembles a paginated, traceable dossier of claim evidence, coverage findings and settlement approvals.
- **Lines of code:** 0 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 7.46 KiB (7,635 bytes; exact application directory footprint).
- **File types:** `.csv`, `.md`, `.pdf`.
- **PII/PCI/other sensitive data:** Claim evidence may contain sensitive personal and property information; restrict access to examiners and disclosure reviewers and apply retention controls.

## Business

Assembles a paginated, traceable dossier of claim evidence, coverage findings and settlement approvals.

**Primary users:** claim examiners, claims supervisors, and disclosure reviewers. **Workflow:** Assemble a provenance-checked evidence manifest; summarize coverage and decision rationale; capture reserve and settlement approvals; apply retention and disclosure controls to the issued dossier.

## Technical

- Tagged PDF
- controlled object storage
- SHA-256 manifest
- document publication workflow

The PDF dossier and its index present claim evidence, decision rationale, approval trace, and retention references in a portable review package.

## Functional Areas

- **1. Evidence manifest and provenance.**
- **2. Coverage decision summary.**
- **3. Reserve and settlement approvals.**
- **4. Retention and disclosure index.**

## ER

- `Claim`
- `EvidenceItem`
- `Decision`
- `Approval`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `documents/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Claims Evidence and Decision Dossier]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: Guidewire claims administration] --> A
  A --> V[Downstream: Gosu claim triage]
```


# APP-709 — Commercial Policy Renewal Pack

## About Repo

- **Description:** Produces controlled renewal packs from approved policy, exposure and underwriting decisions.
- **Lines of code:** 0 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 11.88 KiB (12,169 bytes; exact application directory footprint).
- **File types:** `.csv`, `.doc`, `.docm`, `.docx`, `.dot`, `.dotx`, `.md`, `.odt`, `.rtf`.
- **PII/PCI/other sensitive data:** Policyholder and exposure details are confidential; drafts and issued terms require restricted access and version retention.

## Business

Produces controlled renewal packs from approved policy, exposure and underwriting decisions.

**Primary users:** commercial underwriters, policy administrators, and renewal approvers. **Workflow:** Select the approved policy template and clauses; assemble exposure and claims summaries; review redlines and authority; issue the approved renewal pack and retain its version history.

## Technical

- Microsoft Word
- Open XML
- content controls
- SharePoint approval library

Word templates, clause inventories, and renewal metadata support governed document assembly, redline review, approval, and retention.

## Functional Areas

- **1. Template and clause governance.**
- **2. Exposure summary assembly.**
- **3. Underwriter review and redline.**
- **4. Final issue and retention.**

## ER

- `Policy`
- `RenewalOffer`
- `ClauseSet`
- `ReviewDecision`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `templates/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Commercial Policy Renewal Pack]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: Collateral registry] --> A
  A --> V[Downstream: Document publishing]
```


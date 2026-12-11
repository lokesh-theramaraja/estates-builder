# APP-715 — Outpatient Referral Coordination

## About Repo

- **Description:** Tracks referral completeness, triage priority, appointment offers and provider handoff.
- **Lines of code:** 140 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 14.13 KiB (14,474 bytes; exact application directory footprint).
- **File types:** `.csv`, `.md`, `.srd`, `.srf`, `.srm`, `.srs`, `.sru`, `.srw`, `.srx`.
- **PII/PCI/other sensitive data:** Referral identity and clinical service details are protected health information; restrict access to the care workflow and authorized staff.

## Business

Tracks referral completeness, triage priority, appointment offers and provider handoff.

**Primary users:** referral coordinators, clinical triage nurses, and scheduling staff. **Workflow:** Validate referral identity and clinical documentation; place the referral in a triage queue; offer an appointment within service constraints; record acceptance and hand off the referral to the receiving provider.

## Technical

- SAP PowerBuilder
- DataWindow
- SQL Server
- HL7/FHIR gateway

PowerBuilder windows, data-window resources, and service objects organize referral intake, triage, appointment selection, and provider handoff.

## Functional Areas

- **1. Referral intake and validation.**
- **2. Clinical triage queue.**
- **3. Appointment offer and acceptance.**
- **4. Provider handoff and audit.**

## ER

- `Referral`
- `Patient`
- `ServiceLine`
- `AppointmentOffer`
- `Provider`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `objects/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Outpatient Referral Coordination]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: SAS clinical quality analytics] --> A
  A --> V[Downstream: SharePoint service requests]
```


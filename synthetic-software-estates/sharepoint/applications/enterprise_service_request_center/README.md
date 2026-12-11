# APP-721 — Enterprise Service Request Center

## About Repo

- **Description:** Provides governed service request intake, assignment, approval and knowledge links for internal departments.
- **Lines of code:** 58 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 10.18 KiB (10,422 bytes; exact application directory footprint).
- **File types:** `.aspx`, `.csv`, `.master`, `.md`, `.webpart`, `.xml`.
- **PII/PCI/other sensitive data:** Requests can contain employee contact and workplace details; no real employee data or credentials are included.

## Business

Provides governed service request intake, assignment, approval and knowledge links for internal departments.

**Primary users:** employees, service-desk coordinators, and department approvers. **Workflow:** Submit a categorized request; route it to the responsible department and service-level target; collect required approvals; escalate overdue work; link knowledge and capture closure feedback.

## Technical

- SharePoint Online
- ASP.NET Web Parts
- Microsoft Graph
- Entra ID

SharePoint pages, master-page layout, and web-part descriptors organize request intake, department routing, escalation, and knowledge links.

## Functional Areas

- **1. Request form and taxonomy.**
- **2. Department routing and SLA.**
- **3. Approval and escalation.**
- **4. Knowledge link and closure survey.**

## ER

- `ServiceRequest`
- `Assignment`
- `Approval`
- `ServiceCatalogItem`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `pages/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Enterprise Service Request Center]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: Confluence knowledge hub] --> A
  A --> V[Downstream: Oracle APEX facilities maintenance]
```


# APP-704 — Controlled Document Publishing

## About Repo

- **Description:** Controls policy drafting, review, versioning, accessibility checks and publication across regulated business units.
- **Lines of code:** 0 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 14.33 KiB (14,672 bytes; exact application directory footprint).
- **File types:** `.adoc`, `.csv`, `.doc`, `.docx`, `.epub`, `.md`, `.pdf`.
- **PII/PCI/other sensitive data:** Controlled policies may contain internal control details and business-sensitive information; apply classification and retention controls.

## Business

Controls policy drafting, review, versioning, accessibility checks and publication across regulated business units.

**Primary users:** document authors, document controllers, and compliance reviewers. **Workflow:** Validate document metadata and accessibility; route the controlled draft for review; record sign-off; issue a versioned rendition; apply retention and distribution controls.

## Technical

- AsciiDoc
- OpenDocument/Office formats
- PDF
- Git-backed metadata
- object storage

AsciiDoc and Markdown source define controlled content; structured metadata and Office, EPUB, and PDF renditions support review and publication.

## Functional Areas

- **1. Authoring and metadata validation.**
- **2. Review routing and sign-off.**
- **3. Version and retention control.**
- **4. Accessible publication and distribution.**

## ER

- `Document`
- `Revision`
- `ReviewTask`
- `RetentionRule`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `authoring/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Controlled Document Publishing]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: Confluence knowledge hub] --> A
  A --> V[Downstream: SharePoint service requests]
```


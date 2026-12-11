# APP-719 — Supplier Invoice and ASN Integration

## About Repo

- **Description:** Validates and routes supplier invoices and advance shipment notices between ERP, portal and warehouse systems.
- **Lines of code:** 95 production source LOC (verified nonblank, non-comment lines; tests and documentation excluded).
- **Repo size:** 12.29 KiB (12,590 bytes; exact application directory footprint).
- **File types:** `.camel`, `.csdl`, `.csv`, `.edmx`, `.esr`, `.iflw`, `.md`.
- **PII/PCI/other sensitive data:** Supplier identifiers, invoice totals, and shipment details are confidential commercial data; protect payloads and partner access.

## Business

Validates and routes supplier invoices and advance shipment notices between ERP, portal and warehouse systems.

**Primary users:** supplier integration operators, accounts-payable teams, and receiving coordinators. **Workflow:** Authenticate the trading partner; validate invoice and advance-shipment payloads; map partner fields to canonical messages; deliver to finance and receiving; retry transient failures and quarantine rejected messages for reconciliation.

## Technical

- SAP Integration Suite
- Cloud Integration
- OData
- XSLT
- OAuth2
- SFTP

CPI integration flows connect partner endpoints to canonical invoice and ASN schemas; CSDL and EDMX artifacts define service contracts and message models.

## Functional Areas

- **1. Partner identity and endpoint routing.**
- **2. Invoice schema validation.**
- **3. ASN transformation and delivery.**
- **4. Retry, quarantine and reconciliation.**

## ER

- `Partner`
- `InvoiceMessage`
- `ShipmentNotice`
- `DeliveryAttempt`

Entity identifiers, relationships, and cardinalities are described in `docs/data-model.md`.

## Code Objects

- Platform-native artifacts in `integration/` define the platform-specific domain objects, rules, views, or records for this workflow.
- `docs/business-workflows.md` defines state changes and exceptions; `tests/scenarios.csv` records validation, exception, and review scenarios for the application.
- `integrations/enterprise-contract.md` records inbound and outbound interfaces, validation rules, and exception handling.
- `deployment/operations.md` records platform-specific release, access, reconciliation, and retention controls.

## Enterprise Graph

```mermaid
graph LR
  I[Enterprise Identity and Audit] --> A[Supplier Invoice and ASN Integration]
  A --> D[(Domain records)]
  A --> E[Idempotent enterprise event]
  U[Upstream: Next.js supplier portal] --> A
  A --> V[Downstream: JCL settlement reconciliation]
```


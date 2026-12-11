# SAP Cloud Integration (CPI) Estate

A connected logistics and supply chain application estate for Northstar Meridian Holdings.

## Application Registry

| ID | Application | Domain | Technology | Repository |
|---|---|---|---|---|
| APP-719 | Supplier Invoice and ASN Integration | Logistics and Supply Chain | SAP Integration Suite, Cloud Integration, OData, XSLT, OAuth2, SFTP | [`applications/supplier_invoice_asn_integration/`](./applications/supplier_invoice_asn_integration/) |

## Enterprise Context

**Business purpose:** Validates and routes supplier invoices and advance shipment notices between ERP, portal and warehouse systems.

**Functional areas:** Partner identity and endpoint routing, Invoice schema validation, ASN transformation and delivery, Retry, quarantine and reconciliation.

**Enterprise dependencies:** Next.js supplier portal, JCL settlement reconciliation.

# Business workflows

Validates and routes supplier invoices and advance shipment notices between ERP, portal and warehouse systems.

## 1. Partner identity and endpoint routing

Resolve partner identity and endpoint from the sender profile; reject messages from inactive or unregistered partners.

## 2. Invoice schema validation

Validate invoice identifiers, currency, totals, and mandatory references against the canonical invoice contract.

## 3. ASN transformation and delivery

Transform advance shipment notices into the receiving schema and deliver them with the partner correlation key.

## 4. Retry, quarantine and reconciliation

Retry transient transport failures, quarantine invalid payloads, and reconcile delivery attempts with downstream acknowledgements.

## Control expectations

- Keep source references attached to each approval, exception, and reconciliation handoff.
- Represent incomplete or rejected work with an explicit state and reason rather than dropping it.
- Reconcile input and output totals before closing a batch, forecast period, or publication cycle.
- Restrict sensitive fields and approval actions to the roles defined by the operating model.

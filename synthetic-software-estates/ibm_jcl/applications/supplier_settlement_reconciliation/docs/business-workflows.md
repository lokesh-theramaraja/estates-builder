# Business workflows

Reconciles approved supplier invoices with remittance acknowledgements in a restartable z/OS batch cycle.

## 1. Inbound control validation

Check inbound file identity, record count, control totals, and supplier period before matching begins.

## 2. Invoice-to-remittance matching

Match supplier invoice lines to remittance references and amounts; separate exact matches from toleranced and unmatched cases.

## 3. Exception extract and totals

Write unmatched items and aggregate totals to the exception report for accounts-payable review.

## 4. Restart, purge and archive

Restart only from a completed checkpoint, verify purge criteria, and archive accepted, held, and rejected outputs together.

## Control expectations

- Keep source references attached to each approval, exception, and reconciliation handoff.
- Represent incomplete or rejected work with an explicit state and reason rather than dropping it.
- Reconcile input and output totals before closing a batch, forecast period, or publication cycle.
- Restrict sensitive fields and approval actions to the roles defined by the operating model.

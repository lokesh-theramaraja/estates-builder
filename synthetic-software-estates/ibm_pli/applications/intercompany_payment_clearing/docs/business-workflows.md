# Business workflows

Validates intercompany payment batches, applies ledger controls and emits balanced posting records.

## 1. Record layout and code tables

Validate fixed-width payment records against the shared layout and reject missing identifiers, accounts, or value dates.

## 2. Payment batch validation

Check amount signs, currency support, duplicate request IDs, and batch control totals before posting.

## 3. Currency and balancing rules

Balance debits and credits by legal entity and currency; route imbalanced or unsupported currencies to suspense.

## 4. Posting and suspense reporting

Write posting references for accepted instructions and a reason-coded suspense report for items requiring accounting review.

## Control expectations

- Keep source references attached to each approval, exception, and reconciliation handoff.
- Represent incomplete or rejected work with an explicit state and reason rather than dropping it.
- Reconcile input and output totals before closing a batch, forecast period, or publication cycle.
- Restrict sensitive fields and approval actions to the roles defined by the operating model.

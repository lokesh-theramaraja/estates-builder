# Business workflows

Allocates available stock to confirmed demand while respecting lot quality, priority, safety stock and shipment cutoffs.

## 1. Inventory and reservation schema

Maintain warehouse, SKU, released lot, and demand-line records with the quantities available for allocation.

## 2. ATP and priority allocation

Calculate available-to-promise stock, apply request priority, and reserve eligible lots within a transaction.

## 3. Pick-wave generation

Generate picking waves from confirmed allocations and preserve warehouse and SKU ordering.

## 4. Shortage, reversal and audit

Record shortages and reversals with request identifiers; audit every allocation change and reconcile reserved to picked quantities.

## Control expectations

- Keep source references attached to each approval, exception, and reconciliation handoff.
- Represent incomplete or rejected work with an explicit state and reason rather than dropping it.
- Reconcile input and output totals before closing a batch, forecast period, or publication cycle.
- Restrict sensitive fields and approval actions to the roles defined by the operating model.

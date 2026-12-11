# Business workflows

Schedules and executes work orders with material reservations, operation reporting and lot traceability.

## 1. Order release and component allocation

Release a work order only after required materials are reserved and its routing and quantity are valid.

## 2. Operation start/complete

Record operation start and completion against work center, operator, and planned sequence; reject out-of-order completions.

## 3. Yield and scrap accounting

Post accepted yield and scrap quantities and reconcile them to the work-order planned quantity.

## 4. Lot trace and shipment readiness

Trace consumed material lots to production reports and set shipment readiness only after required operations and quality checks pass.

## Control expectations

- Keep source references attached to each approval, exception, and reconciliation handoff.
- Represent incomplete or rejected work with an explicit state and reason rather than dropping it.
- Reconcile input and output totals before closing a batch, forecast period, or publication cycle.
- Restrict sensitive fields and approval actions to the roles defined by the operating model.

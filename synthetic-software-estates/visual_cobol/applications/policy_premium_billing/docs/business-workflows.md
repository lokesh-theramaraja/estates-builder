# Business workflows

Calculates scheduled premiums, applies payment allocation rules and emits billing notices for active policy terms.

## 1. Policy and rate record mapping

Validate policy term, active status, coverage count, billing frequency, and premium inputs before rating.

## 2. Premium calculation and proration

Apply coverage rate factors, deductible, and installment frequency to calculate a due premium.

## 3. Payment allocation and arrears

Allocate payments to the oldest due schedule, track arrears, and hold unmatched or overpaid items for review.

## 4. Notice production and control totals

Produce billing notices and run control totals; reconcile input, posted, and held record counts before close.

## Control expectations

- Keep source references attached to each approval, exception, and reconciliation handoff.
- Represent incomplete or rejected work with an explicit state and reason rather than dropping it.
- Reconcile input and output totals before closing a batch, forecast period, or publication cycle.
- Restrict sensitive fields and approval actions to the roles defined by the operating model.

# Business workflows

Correlates edge-network telemetry and applies controlled routing decisions during congestion.

## 1. Telemetry intake and normalization

Normalize site identifiers and interval measurements; reject missing timestamps and invalid loss, latency, or capacity values before scoring.

## 2. Quality scoring and policy evaluation

Compare each valid observation with the selected quality-policy revision and return an explicit hold reason for threshold breaches.

## 3. Route-plan publication

Keep passing plans in candidate state until the expected version is approved; publish only approved plans with a positive reservation.

## 4. Replay and operational diagnostics

Replay observations in interval order, ignore duplicate site-period pairs, and retain malformed observations for operational investigation.

## Control expectations

- Keep source references attached to each approval, exception, and reconciliation handoff.
- Represent incomplete or rejected work with an explicit state and reason rather than dropping it.
- Reconcile input and output totals before closing a batch, forecast period, or publication cycle.
- Restrict sensitive fields and approval actions to the roles defined by the operating model.

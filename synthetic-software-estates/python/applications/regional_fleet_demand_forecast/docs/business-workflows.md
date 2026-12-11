# Business workflows

Forecasts vehicle and driver capacity by lane, shift and service promise while exposing uncertainty and overrides.

## 1. Demand and event ingestion

Ingest lane demand observations with interval, booked load, and available capacity; reject invalid or mixed-lane inputs.

## 2. Feature and capacity preparation

Order observations by interval, calculate a baseline, and apply lane-specific trend and seasonal factors.

## 3. Forecast and confidence estimation

Calculate confidence bounds and a capacity reserve, then flag lanes whose reserve exceeds available fleet capacity.

## 4. Planner override and audit

Publish a deterministic forecast run and compare any planner override with the baseline and its recorded reason.

## Control expectations

- Keep source references attached to each approval, exception, and reconciliation handoff.
- Represent incomplete or rejected work with an explicit state and reason rather than dropping it.
- Reconcile input and output totals before closing a batch, forecast period, or publication cycle.
- Restrict sensitive fields and approval actions to the roles defined by the operating model.

# Data model

```mermaid
erDiagram
    Lane ||--o{ DemandSignal : observed by
    DemandSignal ||--o{ ForecastRun : feeds
    ForecastRun ||--o{ CapacityPlan : produces
```

| Entity | Logical key | Relationship |
|---|---|---|
| `Lane` | `lane_id` | one Lane observed by many DemandSignal |
| `DemandSignal` | `demand_signal_id` | many DemandSignal observed by one Lane; one DemandSignal feeds many ForecastRun |
| `ForecastRun` | `forecast_run_id` | many ForecastRun feeds one DemandSignal; one ForecastRun produces many CapacityPlan |
| `CapacityPlan` | `capacity_plan_id` | many CapacityPlan produces one ForecastRun |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

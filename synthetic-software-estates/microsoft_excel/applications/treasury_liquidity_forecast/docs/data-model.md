# Data model

```mermaid
erDiagram
    CashPosition ||--o{ ForecastRun : feeds
    Scenario ||--o{ ForecastRun : parameterizes
    ForecastRun ||--o{ FundingLimit : evaluates
```

| Entity | Logical key | Relationship |
|---|---|---|
| `CashPosition` | `cash_position_id` | one CashPosition feeds many ForecastRun |
| `ForecastRun` | `forecast_run_id` | many ForecastRun feeds one CashPosition; many ForecastRun parameterizes one Scenario; one ForecastRun evaluates many FundingLimit |
| `Scenario` | `scenario_id` | one Scenario parameterizes many ForecastRun |
| `FundingLimit` | `funding_limit_id` | many FundingLimit evaluates one ForecastRun |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

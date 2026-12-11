# Data model

```mermaid
erDiagram
    Account ||--o{ Opportunity : owns
    Account ||--o{ Renewal : renews
    Opportunity ||--o{ ForecastSubmission : included in
```

| Entity | Logical key | Relationship |
|---|---|---|
| `Account` | `account_id` | one Account owns many Opportunity; one Account renews many Renewal |
| `Opportunity` | `opportunity_id` | many Opportunity owns one Account; one Opportunity included in many ForecastSubmission |
| `Renewal` | `renewal_id` | many Renewal renews one Account |
| `ForecastSubmission` | `forecast_submission_id` | many ForecastSubmission included in one Opportunity |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

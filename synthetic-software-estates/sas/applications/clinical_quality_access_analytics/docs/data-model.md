# Data model

```mermaid
erDiagram
    ServiceLine ||--o{ ReferralFact : classifies
    MeasureDefinition ||--o{ ReferralFact : measures
    QualitySnapshot ||--o{ MeasureDefinition : publishes
```

| Entity | Logical key | Relationship |
|---|---|---|
| `ReferralFact` | `referral_fact_id` | many ReferralFact classifies one ServiceLine; many ReferralFact measures one MeasureDefinition |
| `ServiceLine` | `service_line_id` | one ServiceLine classifies many ReferralFact |
| `MeasureDefinition` | `measure_definition_id` | one MeasureDefinition measures many ReferralFact; many MeasureDefinition publishes one QualitySnapshot |
| `QualitySnapshot` | `quality_snapshot_id` | one QualitySnapshot publishes many MeasureDefinition |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

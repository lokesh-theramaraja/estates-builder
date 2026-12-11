# Data model

```mermaid
erDiagram
    PolicyTerm ||--o{ Coverage : contains
    PolicyTerm ||--o{ PremiumSchedule : billed through
    PremiumSchedule ||--o{ Payment : settled by
    PremiumSchedule ||--o{ BillingNotice : notified by
```

| Entity | Logical key | Relationship |
|---|---|---|
| `PolicyTerm` | `policy_term_id` | one PolicyTerm contains many Coverage; one PolicyTerm billed through many PremiumSchedule |
| `Coverage` | `coverage_id` | many Coverage contains one PolicyTerm |
| `PremiumSchedule` | `premium_schedule_id` | many PremiumSchedule billed through one PolicyTerm; one PremiumSchedule settled by many Payment; one PremiumSchedule notified by many BillingNotice |
| `Payment` | `payment_id` | many Payment settled by one PremiumSchedule |
| `BillingNotice` | `billing_notice_id` | many BillingNotice notified by one PremiumSchedule |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

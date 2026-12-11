# Data model

```mermaid
erDiagram
    PolicyPeriod ||--o{ Claim : covers
    Claim ||--o{ Exposure : contains
    Claim ||--o{ Activity : tracks
    Claim ||--o{ Payment : settles
```

| Entity | Logical key | Relationship |
|---|---|---|
| `Claim` | `claim_id` | many Claim covers one PolicyPeriod; one Claim contains many Exposure; one Claim tracks many Activity; one Claim settles many Payment |
| `Exposure` | `exposure_id` | many Exposure contains one Claim |
| `PolicyPeriod` | `policy_period_id` | one PolicyPeriod covers many Claim |
| `Activity` | `activity_id` | many Activity tracks one Claim |
| `Payment` | `payment_id` | many Payment settles one Claim |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

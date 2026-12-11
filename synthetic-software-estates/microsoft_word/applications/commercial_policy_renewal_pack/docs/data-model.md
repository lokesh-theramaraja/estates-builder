# Data model

```mermaid
erDiagram
    Policy ||--o{ RenewalOffer : renews through
    ClauseSet ||--o{ RenewalOffer : applies to
    RenewalOffer ||--o{ ReviewDecision : approved by
```

| Entity | Logical key | Relationship |
|---|---|---|
| `Policy` | `policy_id` | one Policy renews through many RenewalOffer |
| `RenewalOffer` | `renewal_offer_id` | many RenewalOffer renews through one Policy; many RenewalOffer applies to one ClauseSet; one RenewalOffer approved by many ReviewDecision |
| `ClauseSet` | `clause_set_id` | one ClauseSet applies to many RenewalOffer |
| `ReviewDecision` | `review_decision_id` | many ReviewDecision approved by one RenewalOffer |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

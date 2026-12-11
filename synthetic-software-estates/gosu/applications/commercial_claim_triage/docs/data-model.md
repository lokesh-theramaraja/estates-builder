# Data model

```mermaid
erDiagram
    Policy ||--o{ Coverage : defines
    Policy ||--o{ Claim : covers
    Claim ||--o{ EvidenceItem : supported by
    Claim ||--o{ Reserve : estimates
```

| Entity | Logical key | Relationship |
|---|---|---|
| `Claim` | `claim_id` | many Claim covers one Policy; one Claim supported by many EvidenceItem; one Claim estimates many Reserve |
| `Policy` | `policy_id` | one Policy defines many Coverage; one Policy covers many Claim |
| `Coverage` | `coverage_id` | many Coverage defines one Policy |
| `EvidenceItem` | `evidence_item_id` | many EvidenceItem supported by one Claim |
| `Reserve` | `reserve_id` | many Reserve estimates one Claim |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

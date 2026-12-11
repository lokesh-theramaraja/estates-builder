# Data model

```mermaid
erDiagram
    Claim ||--o{ EvidenceItem : supported by
    Claim ||--o{ Decision : assessed by
    Decision ||--o{ Approval : authorized by
```

| Entity | Logical key | Relationship |
|---|---|---|
| `Claim` | `claim_id` | one Claim supported by many EvidenceItem; one Claim assessed by many Decision |
| `EvidenceItem` | `evidence_item_id` | many EvidenceItem supported by one Claim |
| `Decision` | `decision_id` | many Decision assessed by one Claim; one Decision authorized by many Approval |
| `Approval` | `approval_id` | many Approval authorized by one Decision |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

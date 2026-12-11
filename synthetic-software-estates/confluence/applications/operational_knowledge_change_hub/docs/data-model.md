# Data model

```mermaid
erDiagram
    Service ||--o{ Runbook : owns
    Service ||--o{ ChangeRecord : affected by
    Runbook ||--o{ ChangeRecord : reviewed for
    Runbook ||--o{ IncidentReview : informs
```

| Entity | Logical key | Relationship |
|---|---|---|
| `Service` | `service_id` | one Service owns many Runbook; one Service affected by many ChangeRecord |
| `Runbook` | `runbook_id` | many Runbook owns one Service; one Runbook reviewed for many ChangeRecord; one Runbook informs many IncidentReview |
| `ChangeRecord` | `change_record_id` | many ChangeRecord affected by one Service; many ChangeRecord reviewed for one Runbook |
| `IncidentReview` | `incident_review_id` | many IncidentReview informs one Runbook |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

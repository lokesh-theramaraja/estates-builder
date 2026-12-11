# Data model

```mermaid
erDiagram
    Document ||--o{ Revision : has versions
    Revision ||--o{ ReviewTask : requires
    Document ||--o{ RetentionRule : governed by
```

| Entity | Logical key | Relationship |
|---|---|---|
| `Document` | `document_id` | one Document has versions many Revision; one Document governed by many RetentionRule |
| `Revision` | `revision_id` | many Revision has versions one Document; one Revision requires many ReviewTask |
| `ReviewTask` | `review_task_id` | many ReviewTask requires one Revision |
| `RetentionRule` | `retention_rule_id` | many RetentionRule governed by one Document |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

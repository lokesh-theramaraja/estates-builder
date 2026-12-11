# Data model

```mermaid
erDiagram
    Site ||--o{ Observation : reports
    Site ||--o{ RoutePlan : receives
    PolicyRevision ||--o{ RoutePlan : governs
```

| Entity | Logical key | Relationship |
|---|---|---|
| `Site` | `site_id` | one Site reports many Observation; one Site receives many RoutePlan |
| `Observation` | `observation_id` | many Observation reports one Site |
| `RoutePlan` | `route_plan_id` | many RoutePlan receives one Site; many RoutePlan governs one PolicyRevision |
| `PolicyRevision` | `policy_revision_id` | one PolicyRevision governs many RoutePlan |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

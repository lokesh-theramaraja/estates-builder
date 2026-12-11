# Data model

```mermaid
erDiagram
    ServiceCatalogItem ||--o{ ServiceRequest : classifies
    ServiceRequest ||--o{ Assignment : routed through
    ServiceRequest ||--o{ Approval : requires
```

| Entity | Logical key | Relationship |
|---|---|---|
| `ServiceRequest` | `service_request_id` | many ServiceRequest classifies one ServiceCatalogItem; one ServiceRequest routed through many Assignment; one ServiceRequest requires many Approval |
| `Assignment` | `assignment_id` | many Assignment routed through one ServiceRequest |
| `Approval` | `approval_id` | many Approval requires one ServiceRequest |
| `ServiceCatalogItem` | `service_catalog_item_id` | one ServiceCatalogItem classifies many ServiceRequest |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

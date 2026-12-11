# Data model

```mermaid
erDiagram
    FacilityAsset ||--o{ MaintenanceRequest : reported for
    MaintenanceRequest ||--o{ WorkOrder : dispatches
    WorkOrder ||--o{ Inspection : verified by
```

| Entity | Logical key | Relationship |
|---|---|---|
| `FacilityAsset` | `facility_asset_id` | one FacilityAsset reported for many MaintenanceRequest |
| `MaintenanceRequest` | `maintenance_request_id` | many MaintenanceRequest reported for one FacilityAsset; one MaintenanceRequest dispatches many WorkOrder |
| `WorkOrder` | `work_order_id` | many WorkOrder dispatches one MaintenanceRequest; one WorkOrder verified by many Inspection |
| `Inspection` | `inspection_id` | many Inspection verified by one WorkOrder |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

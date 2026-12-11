# Data model

```mermaid
erDiagram
    WorkOrder ||--o{ Operation : routes through
    WorkOrder ||--o{ Reservation : consumes
    MaterialLot ||--o{ Reservation : reserved by
    WorkOrder ||--o{ ProductionReport : reported by
```

| Entity | Logical key | Relationship |
|---|---|---|
| `WorkOrder` | `work_order_id` | one WorkOrder routes through many Operation; one WorkOrder consumes many Reservation; one WorkOrder reported by many ProductionReport |
| `Operation` | `operation_id` | many Operation routes through one WorkOrder |
| `MaterialLot` | `material_lot_id` | one MaterialLot reserved by many Reservation |
| `Reservation` | `reservation_id` | many Reservation consumes one WorkOrder; many Reservation reserved by one MaterialLot |
| `ProductionReport` | `production_report_id` | many ProductionReport reported by one WorkOrder |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

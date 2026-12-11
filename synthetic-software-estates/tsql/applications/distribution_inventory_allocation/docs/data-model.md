# Data model

```mermaid
erDiagram
    Warehouse ||--o{ InventoryLot : holds
    Sku ||--o{ InventoryLot : identifies
    DemandLine ||--o{ Allocation : fulfilled by
    InventoryLot ||--o{ Allocation : reserved by
```

| Entity | Logical key | Relationship |
|---|---|---|
| `Warehouse` | `warehouse_id` | one Warehouse holds many InventoryLot |
| `Sku` | `sku_id` | one Sku identifies many InventoryLot |
| `InventoryLot` | `inventory_lot_id` | many InventoryLot holds one Warehouse; many InventoryLot identifies one Sku; one InventoryLot reserved by many Allocation |
| `DemandLine` | `demand_line_id` | one DemandLine fulfilled by many Allocation |
| `Allocation` | `allocation_id` | many Allocation fulfilled by one DemandLine; many Allocation reserved by one InventoryLot |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

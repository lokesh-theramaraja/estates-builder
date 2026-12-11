# Data model

```mermaid
erDiagram
    Supplier ||--o{ DeliverySlot : books
    Supplier ||--o{ InvoiceCase : raises
    Supplier ||--o{ PortalUser : authorizes
```

| Entity | Logical key | Relationship |
|---|---|---|
| `Supplier` | `supplier_id` | one Supplier books many DeliverySlot; one Supplier raises many InvoiceCase; one Supplier authorizes many PortalUser |
| `DeliverySlot` | `delivery_slot_id` | many DeliverySlot books one Supplier |
| `InvoiceCase` | `invoice_case_id` | many InvoiceCase raises one Supplier |
| `PortalUser` | `portal_user_id` | many PortalUser authorizes one Supplier |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

# Data model

```mermaid
erDiagram
    Partner ||--o{ InvoiceMessage : sends
    Partner ||--o{ ShipmentNotice : sends
    InvoiceMessage ||--o{ DeliveryAttempt : delivered through
    ShipmentNotice ||--o{ DeliveryAttempt : delivered through
```

| Entity | Logical key | Relationship |
|---|---|---|
| `Partner` | `partner_id` | one Partner sends many InvoiceMessage; one Partner sends many ShipmentNotice |
| `InvoiceMessage` | `invoice_message_id` | many InvoiceMessage sends one Partner; one InvoiceMessage delivered through many DeliveryAttempt |
| `ShipmentNotice` | `shipment_notice_id` | many ShipmentNotice sends one Partner; one ShipmentNotice delivered through many DeliveryAttempt |
| `DeliveryAttempt` | `delivery_attempt_id` | many DeliveryAttempt delivered through one InvoiceMessage; many DeliveryAttempt delivered through one ShipmentNotice |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

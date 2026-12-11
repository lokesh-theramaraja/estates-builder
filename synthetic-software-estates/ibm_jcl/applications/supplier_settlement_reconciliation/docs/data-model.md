# Data model

```mermaid
erDiagram
    BatchControl ||--o{ SupplierInvoice : contains
    BatchControl ||--o{ Remittance : contains
    SupplierInvoice ||--o{ MatchResult : matched by
    Remittance ||--o{ MatchResult : matched by
```

| Entity | Logical key | Relationship |
|---|---|---|
| `SupplierInvoice` | `supplier_invoice_id` | many SupplierInvoice contains one BatchControl; one SupplierInvoice matched by many MatchResult |
| `Remittance` | `remittance_id` | many Remittance contains one BatchControl; one Remittance matched by many MatchResult |
| `MatchResult` | `match_result_id` | many MatchResult matched by one SupplierInvoice; many MatchResult matched by one Remittance |
| `BatchControl` | `batch_control_id` | one BatchControl contains many SupplierInvoice; one BatchControl contains many Remittance |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

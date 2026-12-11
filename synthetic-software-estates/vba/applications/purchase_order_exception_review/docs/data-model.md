# Data model

```mermaid
erDiagram
    PurchaseOrder ||--o{ InvoiceLine : matched to
    InvoiceLine ||--o{ VarianceCase : creates
    VarianceCase ||--o{ ReviewDecision : resolved by
```

| Entity | Logical key | Relationship |
|---|---|---|
| `PurchaseOrder` | `purchase_order_id` | one PurchaseOrder matched to many InvoiceLine |
| `InvoiceLine` | `invoice_line_id` | many InvoiceLine matched to one PurchaseOrder; one InvoiceLine creates many VarianceCase |
| `VarianceCase` | `variance_case_id` | many VarianceCase creates one InvoiceLine; one VarianceCase resolved by many ReviewDecision |
| `ReviewDecision` | `review_decision_id` | many ReviewDecision resolved by one VarianceCase |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

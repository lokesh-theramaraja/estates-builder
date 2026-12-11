# Data model

```mermaid
erDiagram
    PostingBatch ||--o{ PaymentInstruction : contains
    PaymentInstruction ||--o{ LedgerAccount : debits or credits
    PostingBatch ||--o{ SuspenseItem : holds exceptions
```

| Entity | Logical key | Relationship |
|---|---|---|
| `PaymentInstruction` | `payment_instruction_id` | many PaymentInstruction contains one PostingBatch; one PaymentInstruction debits or credits many LedgerAccount |
| `LedgerAccount` | `ledger_account_id` | many LedgerAccount debits or credits one PaymentInstruction |
| `PostingBatch` | `posting_batch_id` | one PostingBatch contains many PaymentInstruction; one PostingBatch holds exceptions many SuspenseItem |
| `SuspenseItem` | `suspense_item_id` | many SuspenseItem holds exceptions one PostingBatch |

Domain identifiers are stable within the application; relationships use the listed business keys and preserve the source references required for review.

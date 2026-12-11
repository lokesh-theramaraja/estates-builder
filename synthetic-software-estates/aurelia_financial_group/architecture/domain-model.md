# Shared Banking Domain and ER Model

## Shared identifiers

- `customer_id`: UUID assigned by Core Banking Ledger and referenced by all other applications.
- `account_id`: UUID assigned by Core Banking Ledger.
- `payment_id`, `loan_application_id`, `risk_assessment_id`: UUIDs owned by their respective applications.
- `correlation_id`: propagated across synchronous requests and emitted events for traceability.

## Entities and relationships

```mermaid
erDiagram
  CUSTOMER ||--o{ DEPOSIT_ACCOUNT : owns
  DEPOSIT_ACCOUNT ||--o{ LEDGER_ENTRY : records
  CUSTOMER ||--o{ PAYMENT : initiates
  PAYMENT ||--|{ PAYMENT_LEG : contains
  CUSTOMER ||--o{ LOAN_APPLICATION : submits
  LOAN_APPLICATION ||--o{ RISK_ASSESSMENT : evaluated_by
  PAYMENT ||--o{ RISK_ASSESSMENT : evaluated_by
  CUSTOMER {
    uuid customer_id PK
    string status
    string legal_name
  }
  DEPOSIT_ACCOUNT {
    uuid account_id PK
    uuid customer_id FK
    string currency
    string status
    bigint available_balance_minor
  }
  LEDGER_ENTRY {
    uuid entry_id PK
    uuid account_id FK
    uuid transaction_id
    bigint signed_amount_minor
  }
  PAYMENT {
    uuid payment_id PK
    uuid customer_id
    string status
    string idempotency_key
  }
  PAYMENT_LEG {
    uuid payment_id FK
    uuid account_id
    bigint amount_minor
    string direction
  }
  LOAN_APPLICATION {
    uuid loan_application_id PK
    uuid customer_id
    bigint requested_amount_minor
    string status
  }
  RISK_ASSESSMENT {
    uuid risk_assessment_id PK
    string subject_type
    uuid subject_id
    string decision
  }
```

The ledger owns customer and account master records; payments own payment lifecycle state; lending owns application state; risk owns assessment decisions. Cross-service IDs are references, not shared writable tables.

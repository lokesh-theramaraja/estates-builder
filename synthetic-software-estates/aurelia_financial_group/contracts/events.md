# Business Event Contracts

These are planned event contracts for a durable outbox implementation: `event_id`, `event_type`, `occurred_at` (UTC ISO-8601), `correlation_id`, `schema_version`, and `payload`. Monetary values are integer minor units with an ISO 4217 currency code. Consumers must deduplicate by `event_id`. Sample identifiers are synthetic.

## PaymentPosted v1

Payments and Transfers should publish this after Core Banking Ledger confirms the balanced posting.

```json
{
  "event_id": "evt-sample-1001",
  "event_type": "PaymentPosted",
  "schema_version": 1,
  "occurred_at": "2026-01-15T12:00:00Z",
  "correlation_id": "corr-sample-3001",
  "payload": {
    "payment_id": "pay-sample-2001",
    "customer_id": "cus-sample-4001",
    "amount_minor": 4500,
    "currency": "USD",
    "status": "POSTED"
  }
}
```

## LoanApplicationSubmitted v1

Lending Origination should publish this when the application reaches `SUBMITTED`; it contains references and decision inputs only, not sensitive identity documents.

Payload fields: `loan_application_id`, `customer_id`, `requested_amount_minor`, `currency`, `term_months`, `status`.

## LoanDecisionRecorded v1

Lending Origination should publish this after an authorized underwriting decision. Payload fields: `loan_application_id`, `decision`, `reason_code`, `reviewer_id`, `decided_at`.

# Payments and Transfers

## About

- **Description:** Orchestrates domestic transfers through risk, customer/day limits, payment lifecycle tracking, beneficiary controls, and scheduled-transfer domain workflows.
- **Lines of code:** 1,489 production source LOC (nonblank, non-comment C# lines; tests excluded).
- **Estate size:** 69.15 KiB (70,811 bytes; application directory footprint).
- **Ecosystem scale:** Medium banking ecosystem (6 applications).
- **Programming language:** C#.
- **Platform:** ASP.NET Core 8 minimal API.
- **Code objects count:** 101 named production declarations (types, methods, functions, and API entrypoints).
- **File types:** `.cs`, `.csproj`, `.sql`, `.md`.

## Business

Accepts customer-initiated domestic transfers, validates account/currency rules, requests a fraud decision, reserves daily amount/count capacity, and posts both ledger legs. Payment lifecycle records capture screening, manual review, posting, failure, return, and uncertain-ledger outcomes. Supporting services model verified beneficiaries and recurring transfer schedules with execution leases and retry limits. This sample supports USD, EUR, and GBP in integer minor units.

## Technical

ASP.NET Core endpoint requires an idempotency header. `PaymentService` scopes idempotency by customer, validates account ownership/status, derives new-payee status from the verified beneficiary directory rather than client input, calls Fraud and Risk with a bounded HTTP timeout, reserves limits, and posts to Core Banking Ledger. A lifecycle registry captures versioned transitions and bounded audit history. Beneficiary and schedule domain services are registered as in-memory components but are not exposed through public routes; this sample has no durable repository, authenticated review endpoint, or distributed transaction coordinator.

## ER

`Customer 1:N Payment`; each payment references source and destination `Account` IDs owned by Core Banking Ledger and creates balanced ledger entries there. Lifecycle events are associated with payments. Beneficiaries reference a customer's destination accounts; scheduled transfers reference a source account and beneficiary and create deterministic occurrence idempotency keys.

## Code Objects

- `Program.cs`: dependency registration and `/v1/payments` endpoint.
- `PaymentService.cs`: request records, risk and ledger clients, account validation, stable customer-scoped payment ID, and orchestration/review handling.
- `PaymentLimitPolicy.cs`: per-transfer and daily amount/count checks with idempotent reservation, reversal, and pruning.
- `PaymentLifecycleRegistry.cs`: payment status transitions, optimistic versions, review resolution, and event history.
- `BeneficiaryDirectory.cs`: verification evidence, status changes, ownership scoping, and beneficiary limits.
- `ScheduledTransferService.cs`: recurring schedules, worker leases, deterministic occurrence keys, retries, pause/resume, and cancellation.
- `database/schema.sql`: payment status and idempotency constraints.

## Enterprise Graph

Customer Web Portal calls Payments and Transfers; it calls Fraud and Risk before Core Banking Ledger. `PaymentPosted` is a documented event contract, but publishing is not implemented. See the [organization graph](../../architecture/enterprise-graph.mmd).

## Limitations

Ledger posting, lifecycle, limit, beneficiary, and schedule stores are in memory. Review resolution is a domain operation, not an authenticated public API. The sample does not connect to a real payment rail or provide durable cross-service recovery.

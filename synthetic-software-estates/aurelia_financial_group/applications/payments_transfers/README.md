# Payments and Transfers

## About Repo

- **Description:** Orchestrates domestic transfers through risk, customer/day limits, payment lifecycle tracking, beneficiary controls, and scheduled-transfer domain workflows.
- **Lines of code:** 1,489 production source LOC (nonblank, non-comment C# lines; tests excluded).
- **Repo size:** 2070.67 KiB (2,120,363 bytes; regular files under this application directory).
- **Ecosystem scale:** Medium banking ecosystem (6 applications).
- **Programming language:** C#.
- **Platform:** ASP.NET Core 8 minimal API.
- **Code objects count:** 101 named production declarations (types, methods, functions, and API entrypoints).
- **File types:** `.cs`, `.csproj`, `.jsonl`, `.md`, `.sql`.
- **PII/PCI/other sensitive data:** Customer/account identifiers, beneficiary details, transfer amounts, and audit metadata are sensitive. No cardholder data, live credentials, or real customer records are present.

## Business

Accepts customer-initiated domestic transfers, validates account/currency rules, requests a fraud decision, reserves daily amount/count capacity, and posts both ledger legs. Payment lifecycle records capture screening, manual review, posting, failure, return, and uncertain-ledger outcomes. Supporting services manage verified beneficiaries and recurring transfer schedules with execution leases and retry limits. The service supports USD, EUR, and GBP in integer minor units.

## Technical

The ASP.NET Core endpoint requires an idempotency header. `PaymentService` scopes idempotency by customer, validates account ownership/status, derives new-payee status from the verified beneficiary directory, calls Fraud and Risk with a bounded HTTP timeout, reserves limits, and posts to Core Banking Ledger. A lifecycle registry captures versioned transitions and audit history. Beneficiary and schedule services manage verification evidence, recurring instructions, execution leases, and retries.

## ER

`Customer 1:N Payment`; each payment references source and destination `Account` IDs owned by Core Banking Ledger and creates balanced ledger entries there. Lifecycle events are associated with payments. Beneficiaries reference a customer's destination accounts; scheduled transfers reference a source account and beneficiary and create deterministic occurrence idempotency keys.

## Code Objects

- `Program.cs`: dependency registration and `/v1/payments` endpoint.
- `PaymentService.cs`: request records, risk and ledger clients, account validation, stable customer-scoped payment ID, and orchestration/review handling.
- `PaymentLimitPolicy.cs`: per-transfer and daily amount/count checks with idempotent reservation, reversal, and pruning.
- `PaymentLifecycleRegistry.cs`: payment status transitions, optimistic versions, review resolution, and event history.
- `BeneficiaryDirectory.cs`: verification evidence, status changes, ownership scoping, and beneficiary limits.
- `ScheduledTransferService.cs`: recurring schedules, worker leases, deterministic occurrence keys, retries, pause/resume, and cancellation.
- `tests/CorpusHarness.cs`: dependency-free .NET console regression harness for 3,500 customer/day-limit and beneficiary-review scenarios, including idempotency conflicts.
- `database/schema.sql`: payment status and idempotency constraints.

## Quality Engineering

Run `dotnet run --project tests/CorpusHarness.csproj` from this directory. The console harness references the application project and checks every deterministic record in `testdata/payment_scenarios.jsonl` against `PaymentLimitPolicy`, including prior-day usage, per-transfer limits, daily amount/count limits, and review outcomes.

## Enterprise Graph

Customer Web Portal calls Payments and Transfers; it calls Fraud and Risk before Core Banking Ledger. `PaymentPosted` is a documented event contract, but publishing is not implemented. See the [organization graph](../../architecture/enterprise-graph.mmd).

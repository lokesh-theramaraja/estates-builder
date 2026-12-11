# Payments and Transfers

## About

- **Description:** Orchestrates domestic account transfers through risk assessment and balanced ledger posting.
- **Lines of code:** 133 production source LOC (nonblank C# lines; tests excluded).
- **Estate size:** Medium banking estate (6 applications).
- **Programming language:** C#.
- **Platform:** ASP.NET Core 8 minimal API.
- **Code objects count:** 17 named production objects (six request/response records, rejection exception, risk client and method, ledger client and three methods, payment service and two methods, and top-level API entry point).
- **File types:** `.cs`, `.csproj`, `.sql`, `.md`.

## Business

Accepts customer-initiated domestic transfers, enforces amount/currency/account rules, requests a fraud decision, and posts both ledger legs. This sample supports USD, EUR, and GBP in integer minor units. Rejected risk decisions or ledger conflicts do not return a successful payment status.

## Technical

ASP.NET Core endpoint requires an idempotency header. `PaymentService` validates request invariants and account ownership/status, calls Fraud and Risk with a bounded HTTP timeout, and posts to Core Banking Ledger. A SQL schema documents durable payment state and idempotency key uniqueness; the sample service currently uses in-memory idempotency state.

## ER

`Customer 1:N Payment`; each payment references source and destination `Account` IDs owned by Core Banking Ledger and creates balanced ledger entries there. Payment rows persist amount, currency, status, idempotency key, and correlation ID.

## Code Objects

- `Program.cs`: dependency registration and `/v1/payments` endpoint.
- `PaymentService.cs`: request records, risk client, ledger client, account validation, stable payment ID, and orchestration service.
- `database/schema.sql`: payment status and idempotency constraints.

## Enterprise Graph

Customer Web Portal calls Payments and Transfers; it calls Fraud and Risk before Core Banking Ledger. `PaymentPosted` is a documented event contract, but publishing is not implemented. See the [organization graph](../../architecture/enterprise-graph.mmd).

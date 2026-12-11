# Core Banking Ledger

## About

- **Description:** System of record for customer identities, deposit accounts, balanced transfers, and supporting banking operations.
- **Lines of code:** 1,536 production source LOC (nonblank, non-comment Java lines; tests excluded).
- **Estate size:** 84.52 KiB (86,550 bytes; application directory footprint).
- **Ecosystem scale:** Medium banking ecosystem (6 applications).
- **Programming language:** Java.
- **Platform:** Spring Boot 3 / Java 17 HTTP service; Maven.
- **Code objects count:** 133 named production declarations (types, methods, and endpoints).
- **File types:** `.java`, `.xml`, `.sql`, `.md`.

## Business

Owns customer/account master data and authoritative deposit balances. Supports posted transfers only when both accounts are open, currencies match, funds are available, and the request is idempotent.

## Technical

The Spring Boot service exposes pending customer registration, KYC activation, account opening and reads, plus idempotent transfer posting. The in-memory ledger applies debit and credit updates together under a synchronized operation, records equal and opposite entries, and rejects idempotency-key reuse with changed transfer details. Supporting Java domain services model product catalogs, customer/KYC profiles, account holds, paginated statements and exports, daily transfer limits, and reconciliation. These new services are not all wired to HTTP persistence; PostgreSQL schema supports the existing customer/account relationships and immutable ledger entries. Production posting must use serializable database transactions and an outbox.

## ER

`Customer 1:N DepositAccount 1:N LedgerEntry`; every pair of entries belongs to one `LedgerTransaction`. Account ownership and balances are managed only here. See [shared ER model](../../architecture/domain-model.md).

## Code Objects

- `LedgerService`: validates and posts balanced transfer pairs; offers idempotent retry behavior.
- `AccountProductCatalog`, `CustomerProfileService`, `AccountHoldService`, `StatementService`, `TransferLimitService`, and `LedgerReconciliationService`: focused operational domain services.
- `LedgerService.Account`: account identity, owner, currency, and balance value object.
- `LedgerService.Posting`: immutable posting request/result.
- `LedgerService.LedgerEntry`: immutable signed ledger line; each posting writes a balanced pair.
- `LedgerApplication` and `LedgerController`: Spring Boot application and REST endpoints.
- `LedgerServiceTest` and `BankingOperationsTest`: cover balanced posting, duplicate retry, insufficient funds, profile/product rules, holds, statements, transfer limits, and reconciliation.
- `database/schema.sql`: customer, account, transaction, and entry constraints.

## Enterprise Graph

Customer Web Portal, Payments and Transfers, and Lending Origination call this service. Ledger/account event contracts are documented; durable event publication is not implemented. See the [organization graph](../../architecture/enterprise-graph.mmd).

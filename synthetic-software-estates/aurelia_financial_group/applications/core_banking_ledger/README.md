# Core Banking Ledger

## About

- **Description:** System of record for customer identities, deposit accounts, and balanced monetary transfers.
- **Lines of code:** 185 production source LOC (nonblank Java lines; tests excluded).
- **Estate size:** Medium banking estate (6 applications).
- **Programming language:** Java.
- **Platform:** Spring Boot 3 / Java 17 HTTP service; Maven.
- **Code objects count:** 32 named production types and methods across the ledger service, Spring Boot entry point, and REST controller (tests excluded).
- **File types:** `.java`, `.xml`, `.sql`, `.md`.

## Business

Owns customer/account master data and authoritative deposit balances. Supports posted transfers only when both accounts are open, currencies match, funds are available, and the request is idempotent.

## Technical

The Spring Boot service exposes pending customer registration, KYC activation, account opening and reads, plus idempotent transfer posting. The in-memory ledger applies debit and credit updates together under a synchronized operation, records equal and opposite entries, and rejects idempotency-key reuse with changed transfer details. PostgreSQL schema supports customer/account relationships and immutable ledger entries. Production posting must use serializable database transactions and an outbox.

## ER

`Customer 1:N DepositAccount 1:N LedgerEntry`; every pair of entries belongs to one `LedgerTransaction`. Account ownership and balances are managed only here. See [shared ER model](../../architecture/domain-model.md).

## Code Objects

- `LedgerService`: validates and posts balanced transfer pairs; offers idempotent retry behavior.
- `LedgerService.Account`: account identity, owner, currency, and balance value object.
- `LedgerService.Posting`: immutable posting request/result.
- `LedgerService.LedgerEntry`: immutable signed ledger line; each posting writes a balanced pair.
- `LedgerApplication` and `LedgerController`: Spring Boot application and REST endpoints.
- `LedgerServiceTest`: tests balanced posting, duplicate retry, and insufficient funds.
- `database/schema.sql`: customer, account, transaction, and entry constraints.

## Enterprise Graph

Customer Web Portal, Payments and Transfers, and Lending Origination call this service. Ledger/account event contracts are documented; durable event publication is not implemented. See the [organization graph](../../architecture/enterprise-graph.mmd).

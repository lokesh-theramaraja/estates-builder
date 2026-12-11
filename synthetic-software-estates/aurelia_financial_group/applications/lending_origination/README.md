# Lending Origination

## About

- **Description:** Captures retail and small-business loan applications and enforces eligibility inputs and underwriting lifecycle.
- **Lines of code:** 100 production source LOC (nonblank Python lines; tests excluded).
- **Estate size:** Medium banking estate (6 applications).
- **Programming language:** Python.
- **Platform:** FastAPI service, Python 3.11+.
- **Code objects count:** 10 named production types and functions (camel-case adapter, enum, request/response models, service with 3 methods, and 2 HTTP routes).
- **File types:** `.py`, `.toml`, `.sql`, `.md`.

## Business

Collects loan amount in integer minor units, currency, term, and customer reference; eligible submissions enter underwriting. Existing customers must be active and risk policy must permit submission. Decisions remain distinct from the initial application intake.

## Technical

FastAPI/Pydantic validates UUIDs, amount in integer minor units, supported currency (USD, EUR, or GBP), term, and correlation ID. `LendingService` owns application state. The submission route calls Core Banking Ledger for active customer state, then Fraud and Risk; downstream failures return 503 instead of creating an unverified application.

## ER

Each `LoanApplication` references a Core Banking Ledger `customer_id` without owning customer data. It stores amount in minor currency units, currency, term, lifecycle status, and correlation ID. A production schema should include decision history and reviewer audit.

## Code Objects

- `app.py`: `LoanStatus`, request and response models, `LendingService`, Core/Risk HTTP integration, and FastAPI submission and lookup routes.
- `test_app.py`: successful service submission, inactive customer rejection, and amount validation.
- `database/schema.sql`: relational application schema and customer/time query index.

## Enterprise Graph

Customer Web Portal submits loan applications. Lending Origination verifies customer status with Core Banking Ledger and obtains a decision from Fraud and Risk; loan lifecycle event contracts are documented, but publishing is not implemented. See the [organization graph](../../architecture/enterprise-graph.mmd).

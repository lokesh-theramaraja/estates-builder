# Lending Origination

## About Repo

- **Description:** Manages loan products, application intake, eligibility and underwriting, document checklists, reviewer decisions, and repayment estimates.
- **Lines of code:** 1,768 production source LOC (nonblank, non-comment Python lines; tests excluded).
- **Repo size:** 2568.99 KiB (2,630,649 bytes; regular files under this application directory).
- **Ecosystem scale:** Medium banking ecosystem (6 applications).
- **Programming language:** Python.
- **Platform:** FastAPI service, Python 3.11+.
- **Code objects count:** 107 named production declarations (types, methods, functions, and API routes).
- **File types:** `.jsonl`, `.md`, `.py`, `.sql`, `.toml`.
- **PII/PCI/other sensitive data:** Customer identifiers, employment and income/debt data, credit-check consent, and proof-of-address checklist metadata are sensitive. No document images, payment-card data, or actual customer records are present.

## Business

Offers distinct consumer and small-business products; collects loan purpose, requested amount, term, income/debt data, employment status, and credit-check consent; and tracks application review, document readiness, offers, and repayment estimates. Existing customers must be active and risk policy must permit submission.

## Technical

FastAPI/Pydantic validates typed requests and rejects unknown fields. Submission requires an idempotency header and calls Core Banking Ledger for active customer state, then Fraud and Risk; downstream failures return 503 instead of creating an unverified application. Domain modules calculate underwriting, document checklist state, reviewer recommendations, and amortization schedules.

## ER

Each `LoanApplication` references a Core Banking Ledger `customer_id` without owning customer master data. It stores purpose, employment and financial inputs, amount in minor currency units, currency, term, lifecycle status/version, risk decision, and correlation ID. Product and document metadata are managed by separate domain services.

## Code Objects

- `app.py`: request/response models, Core/Risk HTTP integration, loan product and application routes, reviewer workflow, document checklist and repayment schedule APIs.
- `application_workflow.py`, `underwriting.py`, `repayment_schedule.py`, `product_catalog.py`, `document_checklist.py`, and `lending_domain.py`: application state, affordability rules, loan calculations, product constraints, documents, and shared domain types.
- `test_app.py` and `test_corpus.py`: request validation, workflow transitions, underwriting decisions, repayment calculations, and 3,200 scenario-driven intake checks.
- `database/schema.sql`: relational application schema and customer/time query index.

## Quality Engineering

Run `python -m pytest` from this directory. `testdata/loan_scenarios.jsonl` holds deterministic test customer UUIDs, supported product/currency combinations, affordability inputs, policy outcomes, and rejected amount/currency/risk cases. The pytest harness consumes every row through the workflow, underwriting, and repayment functions.

## Enterprise Graph

Customer Web Portal submits loan applications. Lending Origination verifies customer status with Core Banking Ledger and obtains a decision from Fraud and Risk; loan lifecycle event contracts are documented, but publishing is not implemented. See the [organization graph](../../architecture/enterprise-graph.mmd).

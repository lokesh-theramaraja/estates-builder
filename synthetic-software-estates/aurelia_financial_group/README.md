# Aurelia Financial Group

Aurelia Financial Group is a fictional retail and small-business bank operating across digital channels, payments, deposits, lending, and financial crime controls. This estate models a connected banking ecosystem rather than six standalone examples. Applications use distinct primary languages and communicate through documented HTTP APIs and event contracts. All names, sample records, account identifiers, and amounts are synthetic.

## Applications

| Application | Language and platform | Description | Scenario records | Estate footprint |
|---|---|---|---:|
| [Customer Web Portal](./applications/customer_web_portal/) | TypeScript / React, browser | Customer dashboards, account portfolio, transfers, loan applications, validation, and session notices. | 3,200 | 1,848.93 KiB |
| [Identity and Access](./applications/identity_access/) | Go, HTTP service | Token verification and identity libraries for rotation, sessions, authorization, throttling, and audit. | 4,000 | 1,482.79 KiB |
| [Core Banking Ledger](./applications/core_banking_ledger/) | Java, Spring Boot service | Owns customer/account records, balanced postings, statements, holds, reconciliation, and transfer-limit domain services. | 3,200 | 2,078.52 KiB |
| [Payments and Transfers](./applications/payments_transfers/) | C# / ASP.NET Core service | Orchestrates risk-screened transfers with limit reservation, lifecycle tracking, beneficiary, and scheduled-transfer domain services. | 3,500 | 2,070.67 KiB |
| [Lending Origination](./applications/lending_origination/) | Python / FastAPI service | Loan product catalog, eligibility and underwriting, document checklist, application lifecycle, offers, and repayment schedule. | 3,200 | 2,568.99 KiB |
| [Fraud and Risk](./applications/fraud_risk/) | Rust / Axum service | Explainable risk decisions, versioned policies, velocity aggregates, decision audit, and review-case domain services. | 3,500 | 1,321.22 KiB |

Combined application directory footprint: **11,644,034 bytes (11,371.13 KiB)**. Per-application sizes count regular files under each app directory, including source, tests, configuration, lockfiles, scenario corpora, and README; generated dependencies, caches, and build outputs are excluded. KiB uses 1,024 bytes.

## Application Detail

See each application README for About metrics (source LOC, estate size, code object count, and file types), business responsibility, technical design, ER relationships, code objects, and enterprise graph connections.

## Business Ecosystem

- In the target deployment, the customer identity provider establishes a session and the API gateway verifies its token through Identity and Access before routing portal traffic. Sample services use configurable peer HTTP URLs directly.
- Payments validates source-account ownership and account status, requests a risk decision, reserves daily transfer capacity, tracks idempotent lifecycle events, then asks Core Banking Ledger to post balanced debit and credit entries. Beneficiary and schedule modules model verification, review, execution leases, retries, and cancellation; these domain libraries are not exposed as public HTTP routes.
- Lending Origination verifies the customer and existing account state with Core Banking Ledger, then asks Fraud and Risk for an application risk assessment.
- Core Banking Ledger is the system of record for customer identifiers, deposit accounts, and posted monetary movements.
- Payment and loan event contracts use stable event names and shared customer, account, and correlation identifiers; durable outbox publishing is a documented production extension.

## Shared Contracts

- [API contracts](./contracts/api-contracts.yaml) document the inter-service REST surface.
- [Event contracts](./contracts/events.md) define payment and lending events.
- [Enterprise relationship graph](./architecture/enterprise-graph.mmd) maps systems, ownership, and request/event dependencies.
- [Shared domain and ER model](./architecture/domain-model.md) defines key entities and relationships.

## Estate Characteristics

- Six applications with six distinct primary programming languages and at least 1,000 nonblank production source LOC each.
- Each application README includes requested About, Business, Technical, ER, Code Objects, and Enterprise Graph sections, with measured source LOC and file/object inventories.
- Source, tests, SQL schemas, contracts, and operational notes are included where appropriate.
- Each application includes a stack-native validator or regression harness for its domain-specific scenario corpus. The 20,600 records cover valid, boundary, and rejected workflows and are consumed by the application tests rather than included as unused padding.
- This is a coherent reference estate with tests for applications whose toolchains are available, not a production banking implementation. It does not process real funds or contain credentials; gateway enforcement, durable event publication, and several runtime adapters remain deployment responsibilities.

## Validation

LOC in application READMEs counts nonblank, non-comment production source lines and excludes tests. Code object counts include named production types, functions, methods, and entrypoints, also excluding tests.

- Core Banking Ledger: Maven tests, including all 3,200 ledger scenarios, passed.
- Customer Web Portal: all 3,200 domain-corpus checks and the TypeScript/Vite production build passed.
- Lending Origination: pytest passed (14 tests), including all 3,200 application scenarios.
- Cross-corpus audit: all 20,600 JSONL records parsed with unique scenario identifiers; risk, identity-token, and payment-limit expected outcomes were independently checked.
- Fraud and Risk, Identity and Access, and Payments and Transfers include native Cargo, Go, and .NET regression harnesses, respectively. Those harnesses could not be run here because the Rust, Go, and .NET toolchains are unavailable.

The applications remain illustrative, mostly in-memory implementations; no external bank, payment rail, identity provider, or production database is connected.

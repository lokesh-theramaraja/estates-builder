# Aurelia Financial Group

Aurelia Financial Group is a fictional retail and small-business bank operating across digital channels, payments, deposits, lending, and financial crime controls. This estate models a connected banking ecosystem rather than six standalone examples. Applications use distinct primary languages and communicate through documented HTTP APIs and event contracts. All names, sample records, account identifiers, and amounts are synthetic.

## Applications

| Application | Language and platform | Description |
|---|---|---|
| [Customer Web Portal](./applications/customer_web_portal/) | TypeScript / React, browser | Customer-facing account overview, transfer initiation, and loan application entry point. |
| [Identity and Access](./applications/identity_access/) | Go, HTTP service | Verifies short-lived signed access tokens and provides a trusted token issuance library operation. |
| [Core Banking Ledger](./applications/core_banking_ledger/) | Java, Spring Boot service | Owns customers, deposit accounts, balances, and immutable balanced ledger postings. |
| [Payments and Transfers](./applications/payments_transfers/) | C# / ASP.NET Core service | Orchestrates domestic transfers through fraud checks and atomic ledger posting. |
| [Lending Origination](./applications/lending_origination/) | Python / FastAPI service | Captures applications, verifies active customer status, and manages initial risk-based underwriting status. |
| [Fraud and Risk](./applications/fraud_risk/) | Rust / Axum service | Applies deterministic transaction and lending risk rules and returns explainable decisions. |

## Application Detail

See each application README for About metrics (source LOC, estate size, code object count, and file types), business responsibility, technical design, ER relationships, code objects, and enterprise graph connections.

## Business Ecosystem

- In the target deployment, the customer identity provider establishes a session and the API gateway verifies its token through Identity and Access before routing portal traffic. Sample services use configurable peer HTTP URLs directly.
- Payments validates source-account ownership and account status, requests a risk decision, then asks Core Banking Ledger to post balanced debit and credit entries.
- Lending Origination verifies the customer and existing account state with Core Banking Ledger, then asks Fraud and Risk for an application risk assessment.
- Core Banking Ledger is the system of record for customer identifiers, deposit accounts, and posted monetary movements.
- Payment and loan event contracts use stable event names and shared customer, account, and correlation identifiers; durable outbox publishing is a documented production extension.

## Shared Contracts

- [API contracts](./contracts/api-contracts.yaml) document the inter-service REST surface.
- [Event contracts](./contracts/events.md) define payment and lending events.
- [Enterprise relationship graph](./architecture/enterprise-graph.mmd) maps systems, ownership, and request/event dependencies.
- [Shared domain and ER model](./architecture/domain-model.md) defines key entities and relationships.

## Estate Characteristics

- Six applications with six distinct primary programming languages.
- Each application README includes requested About, Business, Technical, ER, Code Objects, and Enterprise Graph sections, with measured source LOC and file/object inventories.
- Source, tests, SQL schemas, contracts, and operational notes are included where appropriate.
- This is a coherent reference estate with tests for applications whose toolchains are available, not a production banking implementation. It does not process real funds or contain credentials; gateway enforcement, durable event publication, and several runtime adapters remain deployment responsibilities.

## Validation

LOC in application READMEs is the count of nonblank, non-comment production source lines, excluding tests. Code object counts are named production types/functions/entrypoints, excluding tests. No external bank, payment rail, identity provider, or production database is connected.

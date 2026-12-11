# Fraud and Risk

## About

- **Description:** Evaluates payment and lending risk inputs and returns a deterministic, explainable decision for downstream workflows.
- **Lines of code:** 94 production source LOC (nonblank Rust lines; tests excluded).
- **Estate size:** Medium banking estate (6 applications).
- **Programming language:** Rust.
- **Platform:** Rust Axum HTTP service and reusable rule library.
- **Code objects count:** 7 named production types and functions (request/decision/error types, assessment logic, routes, and service entry point).
- **File types:** `.rs`, `.toml`, `.sql`, `.md`.

## Business

Applies an illustrative risk policy to flag repeated failed attempts and high-value transactions on new accounts. `APPROVE`, `REVIEW`, and `DECLINE` are recommendations; regulated policy governance and human review remain outside this sample.

## Technical

The Rust assessment function validates subject, positive amount, and uppercase three-character currency. Decisions are deterministic and include reason codes. Axum exposes the JSON contract used by Payments and Lending. Production feature/model governance remains a separate concern.

## ER

Each assessment stores a subject type (`PAYMENT` or `LOAN`), subject ID, decision, reason code, model version, and correlation ID. Payment and loan records remain owned by their respective applications.

## Code Objects

- `AssessmentRequest`: minimal risk inputs without sensitive identity documents.
- `AssessmentDecision`: machine-readable decision, reason, and manual-review flag.
- `assess`: deterministic validations and sample risk rules.
- `src/main.rs`: health endpoint and HTTP risk assessment route.
- `src/lib.rs`: unit tests cover ordinary approval, high-value new-account review, and invalid amount rejection.
- `database/schema.sql`: risk decision audit table and subject lookup index.

## Enterprise Graph

Payments and Transfers requests risk assessment before ledger posting; Lending Origination requests assessment during loan intake. The service emits no approval side effect and never mutates account or loan state. See the [organization graph](../../architecture/enterprise-graph.mmd).

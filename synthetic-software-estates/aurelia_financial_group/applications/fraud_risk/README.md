# Fraud and Risk

## About Repo

- **Description:** Evaluates payment and lending risk, maintaining versioned policy, velocity, review-case, and decision-audit domain services.
- **Lines of code:** 1,511 production source LOC (nonblank, non-comment Rust lines; tests excluded).
- **Repo size:** 1321.22 KiB (1,352,930 bytes; regular files under this application directory).
- **Ecosystem scale:** Medium banking ecosystem (6 applications).
- **Programming language:** Rust.
- **Platform:** Rust Axum HTTP service and reusable rule library.
- **Code objects count:** 96 named production declarations (types, methods, functions, and HTTP handlers).
- **File types:** `.jsonl`, `.md`, `.rs`, `.sql`, `.toml`.
- **PII/PCI/other sensitive data:** Assessment subject identifiers, transaction amounts, failed-attempt and velocity signals, and review outcomes are sensitive metadata. The service does not store payment-card data or customer identity documents.

## Business

Applies configurable, versioned rules to identify transaction and lending risk, aggregate velocity observations, and open review cases. `APPROVE`, `REVIEW`, and `DECLINE` are recommendations consumed by downstream application workflows; manual review is tracked through the case-management service.

## Technical

The Rust assessment function validates subject, positive amount, and uppercase three-character currency. The service combines policy evaluation, evidence, scores, risk bands, policy version, case-management state, and audit records. Axum exposes the JSON response used by Payments and Lending, with policy versions recorded alongside each decision.

## ER

Each assessment stores a subject type (`PAYMENT` or `LOAN`), subject ID, decision, reason code, score, policy version, evidence, and correlation ID. Review cases and audit events reference assessments; payment and loan records remain owned by their respective applications.

## Code Objects

- `AssessmentRequest`: minimal risk inputs without sensitive identity documents.
- `AssessmentDecision`: machine-readable decision, reason, and manual-review flag.
- `src/policy.rs` and `src/policy_registry.rs`: versioned rules and policy activation.
- `src/velocity.rs`, `src/case_management.rs`, and `src/decision_audit.rs`: behavior aggregates, review queue lifecycle, and audit events.
- `src/risk_service.rs`: assessment orchestration and dependency boundaries.
- `src/main.rs`: health and HTTP assessment endpoints; `src/lib.rs`: reusable rule library, unit tests, and corpus regression coverage.
- `database/schema.sql`: risk decision audit table and subject lookup index.

## Quality Engineering

Run `cargo test` from this directory. The test suite consumes all 3,500 rows in `testdata/risk_scenarios.jsonl`, checking explainable decisions, expected scores/reasons, and rejected subject, amount, and currency inputs against the Rust assessment library.

## Enterprise Graph

Payments and Transfers requests risk assessment before ledger posting; Lending Origination requests assessment during loan intake. The service emits no approval side effect and never mutates account or loan state. See the [organization graph](../../architecture/enterprise-graph.mmd).

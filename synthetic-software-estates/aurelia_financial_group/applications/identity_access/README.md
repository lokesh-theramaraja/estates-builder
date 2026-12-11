# Identity and Access

## About Repo

- **Description:** Verifies short-lived access tokens and provides session, key-rotation, authorization, throttling, and audit building blocks for banking applications.
- **Lines of code:** 1,269 production source LOC (nonblank, non-comment Go lines; tests excluded).
- **Repo size:** 47.87 KiB (49,014 bytes; application directory footprint).
- **Ecosystem scale:** Medium banking ecosystem (6 applications).
- **Programming language:** Go.
- **Platform:** Go HTTP service; standard library only.
- **Code objects count:** 82 named production declarations (types, methods, functions, and entrypoints).
- **File types:** `.go`, `.md`, `.mod`.
- **PII/PCI/other sensitive data:** Identity subjects, roles, refresh credentials, session identifiers, and HMAC signing-key material are sensitive. Test fixtures use non-production keys; no live credentials or payment-card data are present.

## Business

Provides a shared trust boundary for customer portal requests and service-to-service calls. Token subject and role claims support channel authorization; the service is not the customer master or account authority.

## Technical

`Issue` and `Verify` use HMAC-SHA256 with constant-time signature comparison, a minimum 32-byte key, and bounded token expiry. Identity services provide key rotation, refresh-session replay detection, role-based authorization, attempt throttling, and append-only audit events. Token issuance is restricted to trusted identity workflows.

## ER

The service consumes an identity subject and role set and emits signed claims. `sub` corresponds to shared `customer_id` or staff identity; roles are scoped authorization claims, not ownership of domain entities.

## Code Objects

- `internal/identity/token.go`: `Claims`, `Issue`, and `Verify`.
- `internal/identity/keyring.go`, `sessions.go`, `authorization.go`, `attempt_limiter.go`, and `audit.go`: signing-key lifecycle, refresh sessions, policy checks, throttling, and audit records.
- `internal/identity/service.go`: orchestration of identity operations.
- `server.go`: bearer-token verification endpoint and server startup.
- `internal/identity/token_test.go`: issuance/verification, expiry, short-key, and unsupported-algorithm tests.

## Enterprise Graph

The deployment API gateway calls Identity and Access to verify portal tokens. Backend-to-backend calls use trusted internal service URLs. See the [organization graph](../../architecture/enterprise-graph.mmd).

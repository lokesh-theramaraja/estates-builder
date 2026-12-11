# Identity and Access

## About

- **Description:** Verifies short-lived signed access tokens and provides a trusted token issuance library for internal banking applications.
- **Lines of code:** 133 production source LOC (nonblank Go lines; tests excluded).
- **Estate size:** Medium banking estate (6 applications).
- **Programming language:** Go.
- **Platform:** Go HTTP service; standard library only.
- **Code objects count:** 7 named production types and functions across the claims library and HTTP server.
- **File types:** `.go`, `.mod`, `.md`.

## Business

Provides a shared trust boundary for customer portal requests and service-to-service calls. Token subject and role claims support channel authorization; the service is not the customer master or account authority.

## Technical

`Issue` and `Verify` use HMAC-SHA256 with constant-time signature comparison, a minimum 32-byte key, and a 15-minute expiry. The HTTP service verifies bearer tokens; issuing a token is a library operation and must only be invoked behind a trusted identity proof. Production deployment must provision keys through a secret manager, implement key rotation and revocation, and use an established OIDC provider for real identities.

## ER

The service consumes an identity subject and role set and emits signed claims. `sub` corresponds to shared `customer_id` or staff identity; roles are scoped authorization claims, not ownership of domain entities.

## Code Objects

- `internal/identity/token.go`: `Claims`, `Issue`, and `Verify`.
- `server.go`: bearer-token verification endpoint and server startup.
- `internal/identity/token_test.go`: issuance/verification, expiry, short-key, and unsupported-algorithm tests.

## Enterprise Graph

The deployment API gateway calls Identity and Access to verify portal tokens. The sample backend-to-backend calls use trusted internal service URLs. See the [organization graph](../../architecture/enterprise-graph.mmd).

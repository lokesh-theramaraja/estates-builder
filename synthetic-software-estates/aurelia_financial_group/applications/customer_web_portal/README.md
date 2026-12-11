# Customer Web Portal

## About

- **Description:** Browser channel for deposit account overview, transfers, and loan applications.
- **Lines of code:** 101 production source LOC (nonblank TypeScript lines; tests excluded).
- **Estate size:** Medium banking estate (6 applications).
- **Programming language:** TypeScript.
- **Platform:** React browser application.
- **Code objects count:** 7 named production declarations (account summary type, account API client, transfer API client, `Props`, `App`, currency formatter, and global session contract; bootstrap module is described separately).
- **File types:** `.ts`, `.tsx`, `.html`, `.json`, `.md`.

## Business

Serves retail customers who need to view available balances, initiate domestic transfers, and enter the lending journey. It is the customer-facing channel and delegates all financial decisions and account mutations to backend systems.

## Technical

React renders the account summary and invokes same-origin API endpoints with a session access token. Transfer initiation requires a client-generated idempotency key and positive amount. The portal does not calculate authoritative balances or post ledger entries.

## ER

Portal data is read from the Core Banking Ledger. It displays `customer_id`, `account_id`, currency, and available balance in integer minor units; it does not own customer, account, payment, or loan records.

## Code Objects

- `src/api.ts`: account query and transfer API functions with explicit HTTP error reporting.
- `src/App.tsx`: accessible account summary UI and loading/error lifecycle.
- `src/main.tsx`: validates browser root and authenticated session before mounting.
- `index.html`: browser document shell.

## Enterprise Graph

The deployment API gateway verifies the portal's session token through Identity and Access and routes account, payment, and lending requests. See the [organization graph](../../architecture/enterprise-graph.mmd).

## Limitations

The portal expects the authenticated channel to supply `window.aureliaSession` in memory. The static sample does not implement an OIDC login flow, transfer form, or loan form; financial decisions remain server-side.

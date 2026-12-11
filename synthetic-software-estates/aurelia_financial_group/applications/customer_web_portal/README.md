# Customer Web Portal

## About

- **Description:** Browser channel for account portfolios, domestic transfers, and loan applications, with accessible dashboard navigation and customer notices.
- **Lines of code:** 1,136 production source LOC (nonblank, non-comment TypeScript lines; tests excluded).
- **Estate size:** 96.14 KiB (98,447 bytes; application directory footprint).
- **Ecosystem scale:** Medium banking ecosystem (6 applications).
- **Programming language:** TypeScript.
- **Platform:** React browser application.
- **Code objects count:** 70 named production declarations (types, functions, components, and module-level callbacks).
- **File types:** `.ts`, `.tsx`, `.html`, `.json`, `.md`.

## Business

Serves retail customers who need to view available balances, initiate domestic transfers, and enter the lending journey. It is the customer-facing channel and delegates all financial decisions and account mutations to backend systems.

## Technical

React renders a multi-section account dashboard, account portfolio/cards, contextual notices, transfer initiation, and loan application intake. Form validation, currency/loan calculations, session handling, and API error states are separated into focused components and helpers. Transfer initiation uses a client-generated idempotency key. The portal does not calculate authoritative balances or post ledger entries.

## ER

Portal data is read from the Core Banking Ledger. It displays `customer_id`, `account_id`, currency, and available balance in integer minor units; it does not own customer, account, payment, or loan records.

## Code Objects

- `src/api.ts`: account query, transfer, and loan application API functions with explicit HTTP error reporting.
- `src/App.tsx`: accessible dashboard navigation, portfolio loading, notices, and service entry points.
- `src/AccountPortfolio.tsx` and `src/AccountCard.tsx`: account collection and balance presentation.
- `src/TransferForm.tsx` and `src/LoanApplicationForm.tsx`: customer-facing payment and lending workflows with input validation.
- `src/domain.ts`: currency formatting and loan repayment calculations.
- `src/main.tsx`: validates browser root and authenticated session before mounting.
- `index.html`: browser document shell.

## Enterprise Graph

The deployment API gateway verifies the portal's session token through Identity and Access and routes account, payment, and lending requests. See the [organization graph](../../architecture/enterprise-graph.mmd).

## Limitations

The portal expects the authenticated channel to supply `window.aureliaSession` in memory. It does not implement an OIDC login flow; financial decisions and final validation remain server-side.

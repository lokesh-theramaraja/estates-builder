# Meridian Financial Group - Apache Struts Platform

## Overview

Meridian Financial Group is a fictional multinational bank serving retail and small-business customers. Retail Banking owns customer and deposit-account services; Commercial Lending owns loan origination; Risk and Compliance provide policy, KYC, and audit oversight. Technology operates shared identity, API, monitoring, and PostgreSQL services.

## Technology

- Java 11 and Apache Struts 2
- JSP and JSON action responses
- PostgreSQL data model
- Maven WAR packaging
- Legacy application-server deployment

## Application Registry

| ID | Application | Owner | Architecture | Database | APIs |
|---|---|---|---|---|---|
| APP-001 | Customer Account Platform | Retail Banking Technology | Layered monolith | PostgreSQL | `/api/customers`, `/api/accounts` |
| APP-002 | Loan Origination Platform | Lending Technology | Workflow-oriented layered monolith | PostgreSQL | `/api/loan-applications`, `/api/loan-applications/{id}/decision` |

## Shared Domain Model

- **Customer:** Stable UUID owned by the Customer Account Platform; loan origination performs read-only customer lookup.
- **Account:** Belongs to a customer; account numbers are issued by the account platform. Transactions require an active account.
- **Loan application:** References a customer and optional deposit account. Lifecycle: `DRAFT -> SUBMITTED -> UNDER_REVIEW -> APPROVED | DECLINED`.
- **Audit record:** Mutations should capture actor, timestamp, entity, action, and outcome.

## Integrations and Shared Services

| Consumer | Provider | Mechanism | Purpose |
|---|---|---|---|
| Loan Origination | Customer Account Platform | REST/JSON `GET /api/customers/{id}` | Verify customer before loan submission |
| Both applications | Identity and Role Directory | Servlet filter/session role claims | Authenticate operations |
| Both applications | Audit Event Stream | Database audit table | Record mutations |

Shared services include a central customer master, identity and role directory, API gateway, audit event stream, PostgreSQL platform, and document storage.

## Application Relationships

```mermaid
flowchart LR
  CAP[APP-001 Customer Account Platform]
  LOA[APP-002 Loan Origination]
  IAM[Identity and Role Directory]
  DB1[(PostgreSQL: Accounts)]
  DB2[(PostgreSQL: Loans)]
  AUD[Audit Event Stream]
  CAP --> DB1
  LOA --> DB2
  LOA -->|customer lookup REST| CAP
  CAP --> AUD
  LOA --> AUD
  IAM --> CAP
  IAM --> LOA
```

## Structure

- `applications/customer_account_platform`: customer onboarding and deposit account lifecycle
- `applications/loan_origination_platform`: loan intake, validation, and underwriting
- Each application contains source, tests, database assets, API documentation, and deployment notes

## Configuration

Configure PostgreSQL JDBC resources in the application server and set the loan application's `meridian.customer.base-url` to the deployed customer platform. Keep credentials in the server secret store.

## Limitations

The application repositories document their individual persistence and runtime limitations. The shared services and audit stream are architectural interfaces, not deployed services. Only the Java application tests have been executed; no production server or database deployment is included.

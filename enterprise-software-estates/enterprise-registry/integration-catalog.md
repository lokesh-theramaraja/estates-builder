# Integration Catalogue

| Consumer | Provider | Mechanism | Contract | Purpose |
|---|---|---|---|---|
| Loan Origination | Customer Account Platform | REST/JSON | `GET /api/customers/{id}` | Verify customer identity before loan submission |
| Both applications | Identity and Role Directory | Servlet filter/session | Fictional role claims | Authenticate operations |
| Both applications | Audit Event Stream | Database audit table | Enterprise audit record | Record mutations |

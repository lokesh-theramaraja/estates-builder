# Summit PL/I Banking Estate

IBM mainframe PL/I estate for transaction posting and risk reporting using `.pl1`, `.pli`, and include members.

## Application Registry

| ID | Application | Domain | Technology |
|---|---|---|---|
| APP-301 | Transaction Posting | Banking | PL/I |
| APP-302 | Risk Reporting | Banking risk | PL/I |
| APP-714 | Intercompany Payment Clearing | Banking and Financial Services | IBM Enterprise PL/I, z/OS, Db2, sequential datasets, JCL |

## Platform Notes

Transaction Posting demonstrates a transaction record layout and zero-amount check. Risk Reporting demonstrates an exposure threshold. Both examples need production data access, transaction control, and validated business rules.

## Enterprise Context

**Business purpose:** Validates intercompany payment batches, applies ledger controls and emits balanced posting records.

**Functional areas:** Record layout and code tables, Payment batch validation, Currency and balancing rules, Posting and suspense reporting.

**Enterprise dependencies:** IBM JCL settlement reconciliation, T-SQL warehouse allocation.

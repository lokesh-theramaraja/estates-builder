# Atlas JCL Batch Estate

Mainframe JCL estate for nightly close and regulated data feeds. It uses explicit programs, datasets, return-code checks, and job dependencies.

## Application Registry

| ID | Application | Domain | Technology |
|---|---|---|---|
| APP-331 | Nightly Financial Close | Banking | JCL |
| APP-332 | Secure Data Feed | Enterprise data | JCL |
| APP-707 | Supplier Settlement Reconciliation | Supply chain finance | IBM z/OS JCL, COBOL/DB2 batch programs, GDG datasets, enterprise scheduler |

## Platform Notes

Nightly close runs ledger calculation and conditional validation. Secure Data Feed copies inbound data to an outbound dataset. Confirm dataset names, dispositions, security rules, and restart design before submission.

## Required Artefacts

Each application estate contains `.ctl`, `.jcl`, `.prc`, and `.proc` assets. The control files hold business parameters and datasets, `.prc` files document the procedure workflow, `.proc` files provide cataloged JCL procedure bodies, and `.jcl` files define the submitted jobs.

## Enterprise Context

**Business purpose:** Reconciles approved supplier invoices with remittance acknowledgements in a restartable z/OS batch cycle.

**Functional areas:** Inbound control validation, Invoice-to-remittance matching, Exception extract and totals, Restart, purge and archive.

**Enterprise dependencies:** SAP CPI supplier invoice integration, T-SQL warehouse allocation.

# Atlas JCL Batch Estate

Mainframe JCL estate for nightly close and regulated data feeds. It uses explicit programs, datasets, return-code checks, and job dependencies.

## Application Registry

| ID | Application | Domain | Technology |
|---|---|---|---|
| APP-331 | Nightly Financial Close | Banking | JCL |
| APP-332 | Secure Data Feed | Enterprise data | JCL |

## Platform Notes

Nightly close runs ledger calculation and conditional validation. Secure Data Feed copies inbound data to an outbound dataset. Confirm dataset names, dispositions, security rules, and restart design before submission.

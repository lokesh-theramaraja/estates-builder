# Summit DB2 Banking Data Estate

DB2 z/OS and Db2 LUW schemas for general ledger and customer data. Includes DCLGEN templates, DDL constraints, and SQL controls.

## Application Registry

| ID | Application | Domain | Technology |
|---|---|---|---|
| APP-241 | Banking Ledger | Banking accounting | DB2 DDL and DCLGEN |
| APP-242 | Customer Data Platform | Banking master data | DB2 SQL |

## Platform Notes

The ledger schema stores accounts and linked entries; the customer schema stores customer identity and lifecycle status. Review dialect, schema ownership, indexes, and migration policy before applying these sample definitions.

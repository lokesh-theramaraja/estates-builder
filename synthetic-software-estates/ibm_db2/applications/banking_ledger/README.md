# APP-241 - Banking Ledger

## About Repo

- **Description:** Defines core DB2 general-ledger accounts and entries for a banking platform.
- **Lines of code:** 16 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.65 KiB (1,688 bytes; application directory footprint).
- **File types:** `.dclgen`, `.ddl`, `.md`.
- **PII/PCI/other sensitive data:** Account identifiers, balances, and ledger amounts are sensitive financial data. The schema contains no populated account or payment-card records.

## Overview

Defines core DB2 general-ledger accounts and entries for a banking platform.

## Technology

- IBM Db2 SQL DDL
- COBOL-compatible DCLGEN record layout
- Relational referential integrity

## Capabilities

- Store accounts with status and currency
- Record signed monetary ledger entries
- Enforce account references for ledger entries

## Structure

- `ledger.ddl`: account and entry table definitions
- `glentry.dclgen`: host-language layout for a ledger row

## Configuration

Review schema and naming conventions for the target Db2 subsystem before executing the DDL. Generate production DCLGEN output with the subsystem's tooling.

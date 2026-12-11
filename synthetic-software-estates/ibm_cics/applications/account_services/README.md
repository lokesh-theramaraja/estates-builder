# APP-231 - CICS Account Services

## About Repo

- **Description:** Defines a CICS terminal transaction map and resource entries for bank account lookup.
- **Lines of code:** 9 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.58 KiB (1,619 bytes; application directory footprint).
- **File types:** `.bms`, `.csd`, `.md`.
- **PII/PCI/other sensitive data:** Account identifiers and balances are sensitive financial data. The map contains no populated customer records or payment-card data.

## Overview

Defines a CICS terminal transaction map and resource entries for bank account lookup.

## Technology

- CICS BMS map source
- CICS resource definition (CSD) commands
- Mainframe transaction processing

## Capabilities

- Collect an account identifier from a terminal user
- Display a protected account balance field
- Define the `ACCT` transaction and associated mapset/program

## Structure

- `ACCTMAP.bms`: terminal map fields
- `ACCOUNT.csd`: program, mapset, and transaction resources

## Configuration

Assemble the BMS map and install CSD resources in a controlled CICS region. Provide the associated program and account service implementation separately.

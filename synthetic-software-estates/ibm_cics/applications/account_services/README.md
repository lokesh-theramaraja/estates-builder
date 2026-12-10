# APP-231 - CICS Account Services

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

## Limitations

The map and CSD are fragments; no COBOL transaction program, security definitions, or CICS runtime configuration is included.

# APP-232 - CICS Fraud Control

## About Repo

- **Description:** Provides a terminal entry point for transaction review and fraud risk display.
- **Lines of code:** 9 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.55 KiB (1,586 bytes; application directory footprint).
- **File types:** `.bms`, `.csd`, `.md`.
- **PII/PCI/other sensitive data:** Transaction identifiers and risk classifications are sensitive financial-crime metadata. No populated customer records or payment-card data are included.

## Overview

Provides a terminal entry point for transaction review and fraud risk display.

## Technology

- CICS BMS
- CICS CSD resource definitions
- Mainframe banking transactions

## Capabilities

- Accept a transaction identifier
- Present a protected risk-level field
- Define the `FRUD` transaction and mapset resources

## Structure

- `FRAUDMAP.bms`: fraud review terminal fields
- `FRAUD.csd`: program, mapset, and transaction resource definitions

## Configuration

Assemble and install the map and CSD entries in the target CICS region. Connect the transaction to a separately implemented fraud decision service.

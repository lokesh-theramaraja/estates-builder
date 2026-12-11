# APP-261 - Reservation Core

## About Repo

- **Description:** Defines IMS database, program specification, and terminal message format artefacts for airline reservation records.
- **Lines of code:** 9 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.61 KiB (1,650 bytes; application directory footprint).
- **File types:** `.dbd`, `.md`, `.mfs`, `.psb`.
- **PII/PCI/other sensitive data:** Reservation identifiers and travel details can identify passengers and are sensitive PII. Database and message definitions contain no populated passenger records or payment-card data.

## Overview

Defines IMS database, program specification, and terminal message format artefacts for airline reservation records.

## Technology

- IMS DBD
- IMS PSB
- IMS MFS
- Airline mainframe transactions

## Capabilities

- Store reservation segment data
- Define a database PCB and reservation segment access
- Provide an initial message-format definition

## Structure

- `RESVDB.dbd`: reservation database segment layout
- `RESVPSB.psb`: program view of the reservation database
- `RESVMFS.mfs`: reservation terminal message-format definition

## Configuration

Generate and install DBD, PSB, and MFS resources using the target IMS release procedures and validate access intent before deployment.

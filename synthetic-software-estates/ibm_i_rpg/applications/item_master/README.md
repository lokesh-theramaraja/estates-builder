# APP-101 - Item Master

## About Repo

- **Description:** Maintains active manufacturing items, revisions, units of measure, and plant eligibility for Northstar Precision Manufacturing.
- **Lines of code:** 30 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 2.42 KiB (2,479 bytes; application directory footprint).
- **File types:** `.md`, `.rpgle`, `.sqlrpgle`, `.txt`.
- **PII/PCI/other sensitive data:** Item identifiers, descriptions, revisions, and plant eligibility are internal manufacturing data. No personal or payment-card data is modeled.

## Overview

Maintains active manufacturing items, revisions, units of measure, and plant eligibility for Northstar Precision Manufacturing.

## Technology

- IBM i RPGLE
- SQLRPGLE and DB2 for i
- IBM i program objects and 5250 menu integration

## Capabilities

- Represent an active item and engineering revision
- Require a valid item description and status
- Define item and revision database records

## Structure

- `QRPGLESRC/ITMMAINT.rpgle`: item maintenance entry point
- `QSQLSRC/item_schema.sqlrpgle`: item and revision schema
- `deployment/build.txt`: IBM i build and schema commands

## Configuration

Review the `NSM` library and source-stream paths in the build commands for the target IBM i environment. Deploy the RPG program and run the DDL through the site's controlled change process.

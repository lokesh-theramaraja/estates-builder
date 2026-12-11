# APP-103 - Production Scheduling

## About Repo

- **Description:** Plans plant work orders and provides a starting point for releasing due production to shop-floor execution.
- **Lines of code:** 28 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 2.24 KiB (2,295 bytes; application directory footprint).
- **File types:** `.md`, `.rpgle`, `.sqlrpgle`, `.txt`.
- **PII/PCI/other sensitive data:** Work-order identifiers, planned quantities, and production dates are internal manufacturing data. No personal or payment-card data is modeled.

## Overview

Plans plant work orders and provides a starting point for releasing due production to shop-floor execution.

## Technology

- IBM i RPGLE
- SQLRPGLE and DB2 for i
- IBM i batch and interactive program objects

## Capabilities

- Represent a planned production order and planned quantity
- Reject nonpositive planned quantity
- Define production order lifecycle and due date

## Structure

- `QRPGLESRC/WOPLAN.rpgle`: work-order planning entry point
- `QSQLSRC/workorder_schema.sqlrpgle`: work-order table definition
- `deployment/build.txt`: IBM i build and schema commands

## Configuration

Review the `NSM` library and source paths, then compile and apply SQL using the target IBM i release's approved deployment process.

# APP-104 - Shop Floor Execution

## About Repo

- **Description:** Records work-order operation progress, good quantity, and scrap for plant-floor reporting.
- **Lines of code:** 40 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 2.72 KiB (2,787 bytes; application directory footprint).
- **File types:** `.md`, `.rpg`, `.rpgle`, `.sqlrpgle`, `.txt`.
- **PII/PCI/other sensitive data:** Work-order, operation, good-quantity, and scrap records are internal manufacturing data. No personal or payment-card data is modeled.

## Overview

Records work-order operation progress, good quantity, and scrap for plant-floor reporting.

## Technology

- IBM i RPGLE and RPG/36-compatible source
- SQLRPGLE and DB2 for i
- IBM i 5250 and data queue integration patterns

## Capabilities

- Validate that good and scrap quantities are nonnegative
- Associate operation records with work orders
- Define per-operation status and reported quantities

## Structure

- `QRPGLESRC/WOFLOOR.rpgle`: shop-floor transaction program
- `QRPGSRC/FLOOR36.RPG`: legacy fixed-format RPG program
- `QSQLSRC/shopfloor_schema.sqlrpgle`: operation record schema
- `deployment/build.txt`: IBM i build and schema commands

## Configuration

Compile and deploy in an IBM i environment with the required work-order master records and approved library list.

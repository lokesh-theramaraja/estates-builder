# APP-105 - Quality Inspection

## About Repo

- **Description:** Evaluates an inspection result and records disposition for manufacturing lots.
- **Lines of code:** 27 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 2.12 KiB (2,169 bytes; application directory footprint).
- **File types:** `.md`, `.rpgle`, `.sqlrpgle`, `.txt`.
- **PII/PCI/other sensitive data:** Lot, work-order, inspection, and defect records are operationally sensitive manufacturing data. No personal or payment-card data is modeled.

## Overview

Evaluates an inspection result and records disposition for manufacturing lots.

## Technology

- IBM i RPGLE
- SQLRPGLE and DB2 for i
- IBM i quality workflow records

## Capabilities

- Determine an accepted/rejected result from defect count
- Record lot, work-order, and inspection identifiers
- Constrain disposition and defect values in DB2

## Structure

- `QRPGLESRC/QAINSP.rpgle`: inspection disposition program
- `QSQLSRC/quality_schema.sqlrpgle`: inspection record schema
- `deployment/build.txt`: IBM i build and schema commands

## Configuration

Review the `NSM` schema and target source paths, then deploy using controlled IBM i build and SQL procedures.

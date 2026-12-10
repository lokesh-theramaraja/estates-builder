# APP-105 - Quality Inspection

## Overview

Evaluates an inspection result and records disposition for manufacturing lots.

## Technology

- IBM i RPGLE
- SQLRPGLE and DB2 for i
- IBM i quality workflow records

## Capabilities

- Determine an illustrative accepted/rejected result from defect count
- Record lot, work-order, and inspection identifiers
- Constrain disposition and defect values in DB2

## Structure

- `QRPGLESRC/QAINSP.rpgle`: inspection disposition example
- `QSQLSRC/quality_schema.sqlrpgle`: inspection record schema
- `deployment/build.txt`: IBM i build and schema commands

## Configuration

Review the `NSM` schema and target source paths, then deploy using controlled IBM i build and SQL procedures.

## Limitations

Inspection plans, sampling rules, measured characteristics, lot holds, and persistent update logic are not implemented.

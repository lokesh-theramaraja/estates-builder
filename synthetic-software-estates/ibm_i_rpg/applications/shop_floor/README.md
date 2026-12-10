# APP-104 - Shop Floor Execution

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

- `QRPGLESRC/WOFLOOR.rpgle`: shop-floor transaction sample
- `QRPGSRC/FLOOR36.RPG`: legacy fixed-format RPG sample
- `QSQLSRC/shopfloor_schema.sqlrpgle`: operation record schema
- `deployment/build.txt`: IBM i build and schema commands

## Configuration

Compile and deploy in an IBM i environment with the required work-order master records and approved library list.

## Limitations

Labor capture, inventory issues, transactional quantity updates, and operation state enforcement are not implemented. RPG/36 source is illustrative and has not been compiled.

# APP-102 - Inventory Control

## Overview

Controls material balances, warehouse locations, lot status, reservations, and issue validation for plant inventory.

## Technology

- IBM i RPGLE and RPG/36-compatible source
- SQLRPGLE and DB2 for i
- Keyed physical-file and relational database patterns

## Capabilities

- Validate lot availability before issuing stock
- Prevent an issue quantity from exceeding available inventory
- Define plant, location, lot, and quantity balances

## Structure

- `QRPGLESRC/INVTRAN.rpgle`: inventory transaction validation example
- `QRPGSRC/INV36.RPG`: legacy fixed-format RPG sample
- `QSQLSRC/inventory_schema.sqlrpgle`: inventory balance schema
- `deployment/build.txt`: IBM i build and schema commands

## Configuration

Compile using an IBM i toolchain appropriate to the source format. Review the `NSM` schema and source paths before deployment.

## Limitations

Examples do not implement transactional DB2 updates, locking, reservation reconciliation, or cycle-count workflows; the RPG/36 source is a compatibility illustration and has not been compiled.

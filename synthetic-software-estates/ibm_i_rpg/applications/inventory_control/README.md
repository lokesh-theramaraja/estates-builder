# APP-102 - Inventory Control

## About Repo

- **Description:** Controls material balances, warehouse locations, lot status, reservations, and issue validation for plant inventory.
- **Lines of code:** 44 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 2.89 KiB (2,957 bytes; application directory footprint).
- **File types:** `.md`, `.rpg`, `.rpgle`, `.sqlrpgle`, `.txt`.
- **PII/PCI/other sensitive data:** Item, lot, warehouse, and quantity records are operationally sensitive manufacturing data. No personal or payment-card data is modeled.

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

- `QRPGLESRC/INVTRAN.rpgle`: inventory transaction validation program
- `QRPGSRC/INV36.RPG`: legacy fixed-format RPG program
- `QSQLSRC/inventory_schema.sqlrpgle`: inventory balance schema
- `deployment/build.txt`: IBM i build and schema commands

## Configuration

Compile using an IBM i toolchain appropriate to the source format. Review the `NSM` schema and source paths before deployment.

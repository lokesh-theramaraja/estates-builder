# APP-106 - Shipping and Logistics

## About Repo

- **Description:** Defines shipment and shipment-line records and validates lot and quantity before shipping.
- **Lines of code:** 42 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 2.59 KiB (2,651 bytes; application directory footprint).
- **File types:** `.md`, `.rpgle`, `.sqlrpgle`, `.txt`.
- **PII/PCI/other sensitive data:** Shipment, lot, destination, and quantity records are operationally sensitive logistics data. No populated personal or payment-card records are included.

## Overview

Defines shipment and shipment-line records and validates lot and quantity before shipping.

## Technology

- IBM i RPGLE
- SQLRPGLE and DB2 for i
- IBM i 5250 and carrier integration patterns

## Capabilities

- Reject unavailable or quality-held lots
- Prevent shipment quantities exceeding available stock
- Define shipment headers and quantity-bearing shipment lines

## Structure

- `QRPGLESRC/SHIPMENT.rpgle`: shipment validation program
- `QSQLSRC/shipping_schema.sqlrpgle`: shipment and line schema
- `deployment/build.txt`: IBM i build and schema commands

## Configuration

Review the `NSM` schema, target source paths, and approved carrier configuration before deployment to IBM i.

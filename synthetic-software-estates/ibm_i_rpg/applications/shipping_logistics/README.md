# APP-106 - Shipping and Logistics

## Overview

Defines shipment and shipment-line records and demonstrates basic lot and quantity validation before shipping.

## Technology

- IBM i RPGLE
- SQLRPGLE and DB2 for i
- IBM i 5250 and carrier integration patterns

## Capabilities

- Reject unavailable or quality-held lots
- Prevent shipment quantities exceeding available stock
- Define shipment headers and quantity-bearing shipment lines

## Structure

- `QRPGLESRC/SHIPMENT.rpgle`: shipment validation example
- `QSQLSRC/shipping_schema.sqlrpgle`: shipment and line schema
- `deployment/build.txt`: IBM i build and schema commands

## Configuration

Review the `NSM` schema, target source paths, and approved carrier configuration before deployment to IBM i.

## Limitations

The example does not reserve inventory, call carrier services, validate quality records from DB2, or post shipment transactions.

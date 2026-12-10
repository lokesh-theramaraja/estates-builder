# APP-103 - Production Scheduling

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

- `QRPGLESRC/WOPLAN.rpgle`: work-order planning sample
- `QSQLSRC/workorder_schema.sqlrpgle`: work-order table definition
- `deployment/build.txt`: IBM i build and schema commands

## Configuration

Review the `NSM` library and source paths, then compile and apply SQL using the target IBM i release's approved deployment process.

## Limitations

The sample does not calculate capacity, reserve materials, validate revisions, or update order status in DB2.

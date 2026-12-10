# APP-101 - Item Master

## Overview

Maintains active manufacturing items, revisions, units of measure, and plant eligibility for Northstar Precision Manufacturing.

## Technology

- IBM i RPGLE
- SQLRPGLE and DB2 for i
- IBM i program objects and 5250 menu integration

## Capabilities

- Represent an active item and engineering revision
- Require a valid item description and status
- Define item and revision database records

## Structure

- `QRPGLESRC/ITMMAINT.rpgle`: sample item maintenance entry point
- `QSQLSRC/item_schema.sqlrpgle`: item and revision schema
- `deployment/build.txt`: IBM i build and schema commands

## Configuration

Review the `NSM` library and source-stream paths in the build commands for the target IBM i environment. Deploy the RPG program and run the DDL through the site's controlled change process.

## Limitations

The RPG example uses illustrative in-memory values and does not implement DB2 access, revision validation, or a terminal display file.

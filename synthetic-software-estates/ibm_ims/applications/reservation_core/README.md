# APP-261 - Reservation Core

## Overview

Defines IMS database, program specification, and terminal message format artefacts for airline reservation records.

## Technology

- IMS DBD
- IMS PSB
- IMS MFS
- Airline mainframe transactions

## Capabilities

- Store reservation segment data
- Define a database PCB and reservation segment access
- Provide an initial message-format definition

## Structure

- `RESVDB.dbd`: reservation database segment layout
- `RESVPSB.psb`: program view of the reservation database
- `RESVMFS.mfs`: message-format source fragment

## Configuration

Generate and install DBD, PSB, and MFS resources using the target IMS release procedures and validate access intent before deployment.

## Limitations

These are illustrative control statements. No reservation transaction program, IMS runtime configuration, or production recovery design is included.

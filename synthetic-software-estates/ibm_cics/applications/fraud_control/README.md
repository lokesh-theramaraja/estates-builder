# APP-232 - CICS Fraud Control

## Overview

Provides a terminal entry point for transaction review and fraud risk display.

## Technology

- CICS BMS
- CICS CSD resource definitions
- Mainframe banking transactions

## Capabilities

- Accept a transaction identifier
- Present a protected risk-level field
- Define the `FRUD` transaction and mapset resources

## Structure

- `FRAUDMAP.bms`: fraud review terminal fields
- `FRAUD.csd`: program, mapset, and transaction resource definitions

## Configuration

Assemble and install the map and CSD entries in the target CICS region. Connect the transaction to a separately implemented fraud decision service.

## Limitations

Fraud scoring, authorization, audit persistence, and CICS runtime configuration are not included in this resource-definition sample.

# APP-242 - Customer Data Platform

## Overview

Defines a compact customer master table and status index used by banking applications.

## Technology

- IBM Db2 SQL
- Relational customer master data

## Capabilities

- Store a stable customer identifier and display name
- Constrain supported lifecycle statuses
- Index customer status for operational queries

## Structure

- `customer.sql`: customer table and status index DDL

## Configuration

Apply the SQL using a controlled Db2 migration process after validating schema ownership, encoding, and the target Db2 dialect.

## Limitations

This schema is a minimal example and does not implement privacy controls, address history, data masking, or customer lifecycle services.

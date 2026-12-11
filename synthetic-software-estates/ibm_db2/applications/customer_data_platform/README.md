# APP-242 - Customer Data Platform

## About Repo

- **Description:** Defines a compact customer master table and status index used by banking applications.
- **Lines of code:** 7 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.29 KiB (1,321 bytes; application directory footprint).
- **File types:** `.md`, `.sql`.
- **PII/PCI/other sensitive data:** Customer identifiers and display names are PII fields. The schema contains no populated customer records or payment-card data.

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

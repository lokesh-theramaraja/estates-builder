# APP-201 - Regional Operations Desk

## About Repo

- **Description:** Departmental database for tracking regional customers, orders, payments, and locations for FieldWest Services.
- **Lines of code:** 0 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.26 KiB (1,289 bytes; application directory footprint).
- **File types:** `.accdb`, `.md`.
- **PII/PCI/other sensitive data:** Customer, order, payment-status, and location fields are sensitive PII and business data. The database descriptor contains no populated customer or payment-card records.

## Overview

Departmental database for tracking regional customers, orders, payments, and locations for FieldWest Services.

## Technology

- Microsoft Access `.accdb`
- Relational tables and desktop forms
- Windows desktop deployment

## Capabilities

- Maintain customer and location records
- Track order and payment status
- Support a small regional operations team

## Structure

- `operations.accdb`: Access database descriptor defining regional operations tables

## Configuration

Configure the tables, local trusted location, and user permissions in Microsoft Access before use.

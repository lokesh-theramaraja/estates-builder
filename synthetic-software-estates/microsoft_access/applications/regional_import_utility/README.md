# APP-202 - Regional Import Utility

## About Repo

- **Description:** Legacy departmental import database for staging regional partner files and tracking row-level reconciliation exceptions.
- **Lines of code:** 0 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.36 KiB (1,397 bytes; application directory footprint).
- **File types:** `.md`, `.mdb`.
- **PII/PCI/other sensitive data:** Partner import rows and reconciliation exceptions may contain customer, contact, or financial data. The database descriptor contains schema information, not populated personal or payment-card records.

## Overview

Legacy departmental import database for staging regional partner files and tracking row-level reconciliation exceptions.

## Technology

- Microsoft Access `.mdb`
- Import batch, row, and exception tables
- Windows desktop administration

## Capabilities

- Record import batch metadata
- Stage incoming rows before acceptance
- Track failed rows for manual review

## Structure

- `import-job.mdb`: Access database descriptor defining the legacy import tables

## Configuration

Build or open the database with a compatible Microsoft Access installation. Validate source-file layouts and configure import mappings before operational use.

# APP-322 - Audit Export

## About Repo

- **Description:** Provides a REXX batch entry point for exporting an audit date range.
- **Lines of code:** 4 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.21 KiB (1,238 bytes; application directory footprint).
- **File types:** `.exec`, `.md`.
- **PII/PCI/other sensitive data:** Audit datasets and exported security events may contain sensitive operational or user activity. The source contains no populated audit records or payment-card data.

## Overview

Provides a REXX batch entry point for exporting an audit date range.

## Technology

- IBM mainframe REXX
- Exec script (`.exec`)
- Mainframe dataset allocation

## Capabilities

- Require start and end date arguments
- Allocate an audit output dataset
- Report completion to the job log

## Structure

- `export_audit.exec`: date-range validation and output allocation

## Configuration

Configure the dataset name, allocation attributes, and authorized audit source for the target z/OS environment.

# APP-212 - Account Reconciliation

## About Repo

- **Description:** Runs general-ledger reconciliation after the end-of-day close completes.
- **Lines of code:** 5 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.31 KiB (1,339 bytes; application directory footprint).
- **File types:** `.jil`, `.md`.
- **PII/PCI/other sensitive data:** Job schedules, financial dataset names, and reconciliation outputs are operationally and financially sensitive. The job definitions contain no customer-level PII or payment-card records.

## Overview

Runs general-ledger reconciliation after the end-of-day close completes.

## Technology

- AutoSys Workload Automation
- JIL command job
- Banking operations batch

## Capabilities

- Depend on successful end-of-day processing
- Capture standard output and error streams separately
- Run the reconciliation utility

## Structure

- `account-reconcile.jil`: reconciliation command and dependency

## Configuration

Configure the script path, scheduler owner, output dataset paths, and retention controls for the destination environment.

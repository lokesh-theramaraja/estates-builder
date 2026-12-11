# APP-211 - End-of-Day Close

## About Repo

- **Description:** Schedules the banking end-of-day close window and provides a parent job for dependent ledger processing.
- **Lines of code:** 5 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.27 KiB (1,300 bytes; application directory footprint).
- **File types:** `.jil`, `.md`.
- **PII/PCI/other sensitive data:** Financial close schedules, ledger datasets, and return-code outcomes are operationally sensitive. No customer-level PII or payment-card records are included.

## Overview

Schedules the banking end-of-day close window and provides a parent job for dependent ledger processing.

## Technology

- AutoSys Workload Automation
- JIL job definition
- Banking batch operations

## Capabilities

- Define the close control box
- Raise an alarm on box failure
- Gate dependent reconciliation jobs on close completion

## Structure

- `eod-close.jil`: end-of-day control box definition

## Configuration

Import the JIL into the target AutoSys instance with an approved service identity. Configure calendars and alerts in the scheduler environment.

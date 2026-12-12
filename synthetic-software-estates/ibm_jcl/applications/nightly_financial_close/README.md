# APP-331 - Nightly Financial Close

## About Repo

- **Description:** Defines a JCL job for calculating and validating a banking general-ledger close.
- **Lines of code:** 30 production source LOC (nonblank, non-comment lines across `.jcl`, `.ctl`, `.prc`, and `.proc`; tests excluded).
- **Repo size:** 2.09 KiB (2,135 bytes; exact application directory footprint).
- **File types:** `.ctl`, `.jcl`, `.md`, `.prc`, `.proc`.
- **PII/PCI/other sensitive data:** Financial close schedules and ledger dataset names are operationally sensitive. The job definition contains no customer-level PII or payment-card records.

## Overview

Defines a JCL job for calculating and validating a banking general-ledger close.

## Technology

- IBM z/OS JCL
- Mainframe batch utilities and application programs
- Sequential datasets

## Capabilities

- Run ledger close calculation
- Read the daily ledger dataset
- Gate validation based on the calculation return code

## Structure

- `NIGHTCLOSE.jcl`: close calculation and validation job steps

## Configuration

Confirm program names, dataset allocation attributes, scheduler class, and retention policy with the target z/OS operations team.

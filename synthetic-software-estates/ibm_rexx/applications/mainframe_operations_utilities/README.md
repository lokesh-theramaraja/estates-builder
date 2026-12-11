# APP-321 - Mainframe Operations Utilities

## About Repo

- **Description:** Validates the presence of a job name before an operations utility proceeds.
- **Lines of code:** 6 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.13 KiB (1,160 bytes; application directory footprint).
- **File types:** `.md`, `.rexx`.
- **PII/PCI/other sensitive data:** Job names and operations metadata are internal operational information. No customer PII or payment-card data is modeled.

## Overview

Validates the presence of a job name before an operations utility proceeds.

## Technology

- IBM mainframe REXX
- Exec script (`.rexx`)

## Capabilities

- Require a job name argument
- Return a nonzero REXX exit code when input is missing
- Report the job being checked

## Structure

- `check_job.rexx`: job-name validation utility

## Configuration

Run through the site's authorized REXX environment and supply a job name. Configure access to scheduler metadata separately.

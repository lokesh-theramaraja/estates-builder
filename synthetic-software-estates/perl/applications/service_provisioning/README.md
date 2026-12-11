# APP-292 - Service Provisioning

## About Repo

- **Description:** Validates the required identifiers for a device service-provisioning request.
- **Lines of code:** 22 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.89 KiB (1,937 bytes; application directory footprint).
- **File types:** `.md`, `.pl`, `.pm`.
- **PII/PCI/other sensitive data:** Service/device identifiers and provisioning actions are internal operational data. No personal or payment-card data is modeled.

## Overview

Validates the required identifiers for a device service-provisioning request.

## Technology

- Perl
- Reusable module (`.pm`)
- Command-line script (`.pl`)

## Capabilities

- Require service and device identifiers
- Return a success state after validation
- Fail explicitly when required values are missing
- Validate the `SVC-` and `DEV-` identifier formats

## Structure

- `Provisioning.pm`: reusable provisioning validation and result
- `provision.pl`: command-line provisioning entry point

## Configuration

Run `perl provision.pl` with a supported Perl interpreter. The script loads `Provisioning.pm` from its own directory; configure identifiers through the approved provisioning workflow.

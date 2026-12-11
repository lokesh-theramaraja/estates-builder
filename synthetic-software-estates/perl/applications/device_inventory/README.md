# APP-291 - Device Inventory

## About Repo

- **Description:** Validates telecom device serial numbers before accepting imported device records.
- **Lines of code:** 18 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.55 KiB (1,592 bytes; application directory footprint).
- **File types:** `.md`, `.pl`, `.pm`.
- **PII/PCI/other sensitive data:** Device serial numbers and inventory identifiers are operationally sensitive asset data. No personal or payment-card data is modeled.

## Overview

Validates telecom device serial numbers before accepting imported device records.

## Technology

- Perl
- Perl module (`.pm`)
- Import utility (`.pl`)

## Capabilities

- Require a serial number
- Restrict serials to uppercase letters, digits, and hyphens
- Enforce an 8-32 character serial length

## Structure

- `device.pm`: reusable `Relay::Device` validation module
- `import_devices.pl`: command-line validation entry point

## Configuration

Run with a supported Perl interpreter and make the module available in `@INC`. Provide a serial as the first command-line argument.

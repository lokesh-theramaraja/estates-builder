# APP-291 - Device Inventory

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

## Limitations

The utility does not parse an import file or persist devices; the sample uses a local module lookup convention.

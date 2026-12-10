# APP-292 - Service Provisioning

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
- `provision.pl`: command-line example that invokes the module

## Configuration

Run `perl provision.pl` with a supported Perl interpreter. The script loads `Provisioning.pm` from its own directory; replace its illustrative identifiers with inputs from the approved provisioning workflow.

## Limitations

No network device calls, retry policy, durable audit record, or rollback behavior is implemented.

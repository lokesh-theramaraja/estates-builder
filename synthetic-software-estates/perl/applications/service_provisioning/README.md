# APP-292 - Service Provisioning

## Overview

Validates the required identifiers for a device service-provisioning request.

## Technology

- Perl
- Command-line script (`.pl`)

## Capabilities

- Require service and device identifiers
- Return a success state after validation
- Fail explicitly when required values are missing

## Structure

- `provision.pl`: provisioning input validation and sample invocation

## Configuration

Run with a supported Perl interpreter. Replace the illustrative identifiers with inputs from the approved provisioning workflow.

## Limitations

No network device calls, retry policy, durable audit record, or rollback behavior is implemented.

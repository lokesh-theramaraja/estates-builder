# APP-222 - Protocol Gateway

## About Repo

- **Description:** Validates basic gateway message metadata before a telecom protocol adapter routes a payload.
- **Lines of code:** 11 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.67 KiB (1,706 bytes; application directory footprint).
- **File types:** `.c`, `.h`, `.md`.
- **PII/PCI/other sensitive data:** Destination identifiers and message payloads may contain sensitive operational data. No actual customer PII or payment-card data is included.

## Overview

Validates basic gateway message metadata before a telecom protocol adapter routes a payload.

## Technology

- C
- Standard C headers
- Bounded message metadata

## Capabilities

- Reject null or empty messages
- Enforce a maximum 4096-byte payload
- Require a destination identifier

## Structure

- `protocol_gateway.c`: route acceptance checks
- `protocol_gateway.h`: message structure and result codes

## Configuration

Compile with a conforming C compiler and call `route_message` before passing data to a protocol-specific transport.

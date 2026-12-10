# APP-222 - Protocol Gateway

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

## Limitations

This sample validates metadata only; it does not parse wire protocols, authenticate peers, or transmit data.

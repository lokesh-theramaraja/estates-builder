# APP-221 - Network Monitor

## About Repo

- **Description:** Evaluates telemetry for telecom devices and assigns alarm codes for packet loss, latency, or invalid input.
- **Lines of code:** 11 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.71 KiB (1,754 bytes; application directory footprint).
- **File types:** `.c`, `.h`, `.md`.
- **PII/PCI/other sensitive data:** Device identifiers and network telemetry, including latency and packet-loss measurements, are operationally sensitive. No customer PII or payment-card data is included.

## Overview

Evaluates telemetry for telecom devices and assigns alarm codes for packet loss, latency, or invalid input.

## Technology

- C
- Standard C headers
- Caller-supplied device telemetry

## Capabilities

- Detect packet loss above the configured threshold
- Detect latency above the configured threshold
- Reject a null device-state pointer

## Structure

- `network_monitor.c`: alarm decision logic
- `network_monitor.h`: device state and alarm declarations

## Configuration

Compile the C source with a conforming C compiler and link it into the telemetry collector. Threshold units are percent and milliseconds.

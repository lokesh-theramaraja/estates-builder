# APP-221 - Network Monitor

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

## Limitations

The module contains no device I/O, persistence, alert transport, or thread-safety layer. Thresholds are illustrative constants.

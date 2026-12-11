# C++ Estate

A connected telecommunications application estate for Northstar Meridian Holdings.

## Application Registry

| ID | Application | Domain | Technology | Repository |
|---|---|---|---|---|
| APP-701 | Signal Quality Gateway | Telecommunications | C++20, CMake, PostgreSQL, OpenTelemetry, Linux containers | [`applications/signal_quality_gateway/`](./applications/signal_quality_gateway/) |

## Enterprise Context

**Business purpose:** Correlates edge-network telemetry and applies controlled routing decisions during congestion.

**Functional areas:** Telemetry intake and normalization, Quality scoring and policy evaluation, Route-plan publication, Replay and operational diagnostics.

**Enterprise dependencies:** Network provisioning and telemetry collectors, Python fleet forecasting.

# Go Estate

## Overview

Meridian Group's Logistics and Supply Chain team uses this platform for **Shipment Exception API**. The workflow covers: The API accepts carrier exception notices, validates tracking identifiers, and publishes normalized updates for customer service.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-911 | [`shipment_exception_api`](./applications/shipment_exception_api/) | Logistics and Supply Chain | Shipment Exception API | Go, net/http, Go modules |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.go`, `.mod`, `.sum`, `.work`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. The Go `.sum` record is a synthetic checksum fixture and is not module-verified.

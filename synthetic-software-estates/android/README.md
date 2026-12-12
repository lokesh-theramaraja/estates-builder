# Android Estate

## Overview

Meridian Group's Logistics and Supply Chain team uses this platform for **Field Service Dispatch**. The workflow covers: A technician accepts a service stop, records arrival, and closes it only after required inspection steps are complete.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-901 | [`field_service_dispatch`](./applications/field_service_dispatch/) | Logistics and Supply Chain | Field Service Dispatch | Java, Kotlin, Android SDK |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.java`, `.kt`, `.kts`, `.xml`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

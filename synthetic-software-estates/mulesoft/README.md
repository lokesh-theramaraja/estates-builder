# MuleSoft Estate

## Overview

Meridian Group's Logistics and Supply Chain team uses this platform for **Carrier Event Mediation**. The workflow covers: The integration normalizes carrier payloads, enriches them with shipment references, and publishes a canonical event.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-922 | [`carrier_event_mediation`](./applications/carrier_event_mediation/) | Logistics and Supply Chain | Carrier Event Mediation | Mule 4, DataWeave, RAML |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.dwl`, `.json`, `.mule`, `.properties`, `.raml`, `.xml`, `.yaml`, `.yml`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

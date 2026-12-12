# Vue Estate

## Overview

Meridian Group's Logistics and Supply Chain team uses this platform for **Fleet Capacity Board**. The workflow covers: Dispatchers review vehicle capacity by depot and shift, then reserve a suitable vehicle for a planned route.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-935 | [`fleet_capacity_board`](./applications/fleet_capacity_board/) | Logistics and Supply Chain | Fleet Capacity Board | Vue 3, Composition API |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.vue`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

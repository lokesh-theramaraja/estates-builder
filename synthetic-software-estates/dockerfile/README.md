# Container Delivery Estate

## Overview

Meridian Group's Logistics and Supply Chain team uses this platform for **Warehouse Label Service**. The workflow covers: The service renders carrier labels from validated parcel data and is deployed consistently across staging and production.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-908 | [`warehouse_label_service`](./applications/warehouse_label_service/) | Logistics and Supply Chain | Warehouse Label Service | OCI containers, Helmfile, Kustomize |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.containerfile`, `.dockerfile`, `.helmfile`, `.kustomization`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

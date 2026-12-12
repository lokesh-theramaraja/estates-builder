# OpenAPI Estate

## Overview

Meridian Group's Manufacturing team uses this platform for **Supplier Commitment API**. The workflow covers: Suppliers submit revised shipment commitments and procurement teams query the latest accepted date by purchase order.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-925 | [`supplier_commitment_api`](./applications/supplier_commitment_api/) | Manufacturing | Supplier Commitment API | OpenAPI 3.1, JSON, YAML |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.json`, `.yaml`, `.yml`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

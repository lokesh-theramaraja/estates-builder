# Terraform Estate

## Overview

Meridian Group's Enterprise Platform Engineering team uses this platform for **Regional Event Ingestion**. The workflow covers: Infrastructure provisions a private event-ingestion endpoint, encrypted queue, and least-privilege writer identity per region.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-933 | [`regional_event_ingestion`](./applications/regional_event_ingestion/) | Enterprise Platform Engineering | Regional Event Ingestion | Terraform, HCL, cloud-neutral infrastructure patterns |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.hcl`, `.tf`, `.tf.json`, `.tftpl`, `.tfvars`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

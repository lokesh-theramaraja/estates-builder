# Salesforce Estate

## Overview

Meridian Group's Customer Relationship Management team uses this platform for **Service Entitlement Console**. The workflow covers: A support agent checks service entitlement, captures a case note, and routes unresolved incidents by product tier.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-929 | [`service_entitlement_console`](./applications/service_entitlement_console/) | Customer Relationship Management | Service Entitlement Console | Apex, Visualforce, Salesforce metadata |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.cls`, `.page`, `.trigger`, `.xml`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

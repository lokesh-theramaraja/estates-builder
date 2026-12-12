# ServiceNow Estate

## Overview

Meridian Group's Enterprise IT Operations team uses this platform for **Major Incident Coordination**. The workflow covers: Service desk operators declare a major incident, assign an incident commander, and maintain an audited update cadence.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-931 | [`incident_major_event`](./applications/incident_major_event/) | Enterprise IT Operations | Major Incident Coordination | ServiceNow-style UI policy and server scripts |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.css`, `.js`, `.json`, `.xml`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

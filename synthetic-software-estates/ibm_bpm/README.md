# IBM BPM Estate

## Overview

Meridian Group's Procurement team uses this platform for **Vendor Onboarding Process**. The workflow covers: The process gathers tax, banking, and risk attestations, then routes approval according to vendor spend tier.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-915 | [`vendor_onboarding_process`](./applications/vendor_onboarding_process/) | Procurement | Vendor Onboarding Process | IBM BPM process models, BPMN, XPDL |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.bpmn`, `.bpmn2`, `.json`, `.twx`, `.xml`, `.xpdl`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. The `.twx` text descriptor is not a native IBM BPM export archive.

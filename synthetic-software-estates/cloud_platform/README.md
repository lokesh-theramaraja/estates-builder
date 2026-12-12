# Cloud Platform Estate

## Overview

Meridian Group's Enterprise Platform Engineering team uses this platform for **Cloud Release Control**. The workflow covers: Platform operators review an application release against service ownership, environment policy, and change-window metadata.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-905 | [`cloud_release_control`](./applications/cloud_release_control/) | Enterprise Platform Engineering | Cloud Release Control | Cloud application descriptors, component metadata |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.am`, `.apm`, `.app`, `.cmp`, `.component`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Vendor-specific `.am`, `.apm`, `.app`, `.cmp`, and `.component` packaging is not verifiable.

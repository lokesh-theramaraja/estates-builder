# Mendix Estate

## Overview

Meridian Group's Manufacturing team uses this platform for **Maintenance Request Hub**. The workflow covers: Plant staff report asset issues, attach work context, and route priority requests to maintenance planners.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-920 | [`maintenance_request_hub`](./applications/maintenance_request_hub/) | Manufacturing | Maintenance Request Hub | Mendix model and package descriptors |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.mda`, `.mpk`, `.mpr`, `.mxmodule`, `.mxsolution`, `.xml`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Mendix `.mda`, `.mpk`, `.mpr`, `.mxmodule`, and `.mxsolution` files are text descriptors, not verified native exports.

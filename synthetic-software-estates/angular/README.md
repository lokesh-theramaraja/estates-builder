# Angular Estate

## Overview

Meridian Group's Manufacturing team uses this platform for **Supplier Quality Portal**. The workflow covers: Supplier quality teams triage non-conformance reports, request corrective actions, and verify evidence before releasing a lot.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-902 | [`supplier_quality_portal`](./applications/supplier_quality_portal/) | Manufacturing | Supplier Quality Portal | Angular, TypeScript, SCSS |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.html`, `.scss`, `.ts`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

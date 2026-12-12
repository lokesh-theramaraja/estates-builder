# Delphi Estate

## Overview

Meridian Group's Healthcare and Life Sciences team uses this platform for **Clinic Supply Requisition**. The workflow covers: Clinic clerks prepare supply requisitions from minimum-stock alerts and route controlled items for pharmacist approval.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-907 | [`clinic_supply_requisition`](./applications/clinic_supply_requisition/) | Healthcare and Life Sciences | Clinic Supply Requisition | Delphi, Object Pascal, VCL |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.dpr`, `.pas`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

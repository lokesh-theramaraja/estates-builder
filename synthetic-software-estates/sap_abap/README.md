# SAP ABAP Estate

## Overview

Meridian Group's Procurement team uses this platform for **Purchase Requisition Release**. The workflow covers: A buyer validates requisition account assignment and routes release according to amount and cost-center ownership.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-930 | [`purchase_requisition_release`](./applications/purchase_requisition_release/) | Procurement | Purchase Requisition Release | ABAP, SAP procurement workflow |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.abap`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

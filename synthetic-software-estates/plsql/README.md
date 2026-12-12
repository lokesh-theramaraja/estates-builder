# PL/SQL Estate

## Overview

Meridian Group's Logistics and Supply Chain team uses this platform for **Inventory Reorder Planning**. The workflow covers: The database package calculates reorder proposals from on-hand stock, open purchase orders, and lead-time demand.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-927 | [`inventory_reorder_planning`](./applications/inventory_reorder_planning/) | Logistics and Supply Chain | Inventory Reorder Planning | Oracle PL/SQL, PostgreSQL comparison queries |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.pkb`, `.pks`, `.pls`, `.sql`, `.xml`, `.pgsql`, `.psql`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

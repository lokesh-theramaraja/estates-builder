# Easytrieve Estate

## Overview

Meridian Group's Banking and Financial Services team uses this platform for **Daily Settlement Extract**. The workflow covers: Operations extracts settled transactions by business date and reconciles record counts before downstream posting.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-909 | [`daily_settlement_extract`](./applications/daily_settlement_extract/) | Banking and Financial Services | Daily Settlement Extract | Easytrieve Plus, sequential files |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.ezt`, `.ezy`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

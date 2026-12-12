# Pega Estate

## Overview

Meridian Group's Banking and Financial Services team uses this platform for **Fraud Dispute Casework**. The workflow covers: Caseworkers collect a dispute reason, validate transaction evidence, and route provisional-credit review to an authorized queue.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-926 | [`fraud_dispute_casework`](./applications/fraud_dispute_casework/) | Banking and Financial Services | Fraud Dispute Casework | Pega-style case rule descriptors and export package |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.json`, `.prxml`, `.xml`, `.zip`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. The ZIP is a valid generic package, not a native Pega export; `.prxml` is illustrative XML.

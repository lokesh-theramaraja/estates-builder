# Java Estate

## Overview

Meridian Group's Banking and Financial Services team uses this platform for **Treasury Cash Position**. The workflow covers: Treasury consolidates account balances and pending settlements into a dated liquidity position for review.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-917 | [`treasury_cash_position`](./applications/treasury_cash_position/) | Banking and Financial Services | Treasury Cash Position | Java 21, domain services |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.java`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

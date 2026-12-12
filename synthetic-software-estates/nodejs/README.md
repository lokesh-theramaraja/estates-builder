# Node.js Estate

## Overview

Meridian Group's Retail and E-commerce team uses this platform for **Returns Authorization Portal**. The workflow covers: Customers request a return, receive a reason-specific decision, and obtain a return label for eligible items.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-923 | [`returns_authorization_portal`](./applications/returns_authorization_portal/) | Retail and E-commerce | Returns Authorization Portal | Node.js, TypeScript, React |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.cjs`, `.js`, `.jsx`, `.mjs`, `.ts`, `.tsx`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

# GraphQL Estate

## Overview

Meridian Group's Retail and E-commerce team uses this platform for **Customer Order Graph**. The workflow covers: Support agents query an order's fulfillment timeline and request a trace when carrier milestones are stale.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-912 | [`customer_order_graph`](./applications/customer_order_graph/) | Retail and E-commerce | Customer Order Graph | GraphQL schema and operation documents |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.gql`, `.graphql`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

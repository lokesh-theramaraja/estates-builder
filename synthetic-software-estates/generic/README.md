# Generic Configuration Estate

## Overview

Meridian Group's Enterprise Operations team uses this platform for **Enterprise Partner Registry**. The workflow covers: Operations records partner capabilities, supported regions, contact routing, and onboarding status in a portable registry.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-910 | [`enterprise_partner_registry`](./applications/enterprise_partner_registry/) | Enterprise Operations | Enterprise Partner Registry | JSON, XML, YAML, plain-text configuration |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.json`, `.txt`, `.xml`, `.yaml`, `.yml`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

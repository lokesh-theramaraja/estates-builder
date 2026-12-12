# Mainframe Estate

## Overview

Meridian Group's Insurance and Risk Management team uses this platform for **Policy Renewal Batch**. The workflow covers: A mainframe batch selects policies approaching renewal, validates coverage dates, and presents exception work through a terminal map.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-918 | [`policy_renewal_batch`](./applications/policy_renewal_batch/) | Insurance and Risk Management | Policy Renewal Batch | z/OS batch, COBOL, assembler, BMS |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.ams`, `.asm`, `.bms`, `.cbl`, `.cob`, `.copy`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

# HLASM Estate

## Overview

Meridian Group's Banking and Financial Services team uses this platform for **Ledger Control Totals**. The workflow covers: A batch routine totals signed ledger postings by currency and emits a control record for reconciliation.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-914 | [`ledger_control_totals`](./applications/ledger_control_totals/) | Banking and Financial Services | Ledger Control Totals | IBM High Level Assembler, macro library |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.asm`, `.mac`, `.s`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

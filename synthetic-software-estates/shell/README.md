# Shell Automation Estate

## Overview

Meridian Group's Enterprise Operations team uses this platform for **Secure File Delivery**. The workflow covers: A controlled job validates an outbound file, stages it atomically, and records a delivery receipt for partner operations.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-932 | [`secure_file_delivery`](./applications/secure_file_delivery/) | Enterprise Operations | Secure File Delivery | Bash, Windows command, Fish, KornShell, PowerShell, Zsh |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.bash`, `.bat`, `.cmd`, `.fish`, `.ksh`, `.ps1`, `.psd1`, `.psm1`, `.sh`, `.zsh`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

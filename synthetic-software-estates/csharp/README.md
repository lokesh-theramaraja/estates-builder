# ASP.NET Web Forms Estate

## Overview

Meridian Group's Human Resources team uses this platform for **Benefits Casework**. The workflow covers: HR caseworkers review employee benefit changes, validate effective dates, and publish a decision to the employee portal.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-904 | [`benefits_casework`](./applications/benefits_casework/) | Human Resources | Benefits Casework | C#, ASP.NET Web Forms |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.asax`, `.ascx`, `.ashx`, `.asmx`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

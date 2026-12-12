# Microsoft Project Manifests Estate

## Overview

Meridian Group's Enterprise Resource Planning team uses this platform for **Project Cost Forecast**. The workflow covers: A small .NET solution builds approved labor forecasts from project assignments and rate-card inputs.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-919 | [`project_cost_forecast`](./applications/project_cost_forecast/) | Enterprise Resource Planning | Project Cost Forecast | .NET SDK project manifests, C#, F#, VB.NET |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.csproj`, `.fsproj`, `.vbproj`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

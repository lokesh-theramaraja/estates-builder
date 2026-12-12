# Microsoft Power Platform Estate

## Overview

Meridian Group's Human Resources team uses this platform for **Travel Exception Approval**. The workflow covers: Employees submit travel exceptions with business purpose and cost estimate; managers approve or return incomplete requests.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-928 | [`travel_exception_approval`](./applications/travel_exception_approval/) | Human Resources | Travel Exception Approval | Power Apps formulas, Power Fx, PCF |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.fx.yaml`, `.json`, `.msapp`, `.pa.yaml`, `.pcfproj`, `.xaml`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. The `.msapp` ZIP is a test package, not a native Power Apps export.

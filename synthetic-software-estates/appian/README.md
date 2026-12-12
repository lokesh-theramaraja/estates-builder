# Appian Estate

## Overview

Meridian Group's Insurance and Risk Management team uses this platform for **Claims Intake Workflow**. The workflow covers: Claims staff capture a first notice, route it by severity, and request missing evidence before an adjuster assignment.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-903 | [`claims_intake_workflow`](./applications/claims_intake_workflow/) | Insurance and Risk Management | Claims Intake Workflow | Appian low-code process model, SAIL, XML |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.appian`, `.rule`, `.sail`, `.xml`, `.xsd`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Appian exports and runtime behavior are not verifiable from the representative text assets.

# iOS Estate

## Overview

Meridian Group's Healthcare and Life Sciences team uses this platform for **Member Visit Check-in**. The workflow covers: A clinic member checks in, confirms appointment details, and receives a queue token without exposing other patients' data.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-916 | [`member_visit_checkin`](./applications/member_visit_checkin/) | Healthcare and Life Sciences | Member Visit Check-in | Swift, Objective-C, UIKit |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.h`, `.m`, `.swift`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

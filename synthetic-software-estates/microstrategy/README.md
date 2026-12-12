# MicroStrategy Estate

## Overview

Meridian Group's Banking and Financial Services team uses this platform for **Branch Service Scorecard**. The workflow covers: Analysts compare branch queue times, service completion, and survey response trends for the weekly operating review.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-921 | [`branch_service_scorecard`](./applications/branch_service_scorecard/) | Banking and Financial Services | Branch Service Scorecard | MicroStrategy-style project descriptors, SQL |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.json`, `.mstr`, `.mstrs`, `.prj`, `.sql`, `.xml`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. MicroStrategy `.mstr`, `.mstrs`, and `.prj` files are text descriptors, not verified native exports.

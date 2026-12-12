# Jupyter Notebook Estate

## Overview

Meridian Group's Retail and E-commerce team uses this platform for **Demand Variance Review**. The workflow covers: Analysts compare forecast and actual unit demand by product family and flag persistent bias for replenishment review.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-924 | [`demand_variance_review`](./applications/demand_variance_review/) | Retail and E-commerce | Demand Variance Review | Jupyter, Python, pandas |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.ipynb`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

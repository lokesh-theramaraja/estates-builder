# COBOL Estate

## Overview

Meridian Group's Insurance and Risk Management team uses this platform for **Premium Billing Reconciliation**. The workflow covers: The nightly billing job validates premium remittances, applies policy allocations, and reports unmatched amounts for review.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-906 | [`premium_billing_reconciliation`](./applications/premium_billing_reconciliation/) | Insurance and Risk Management | Premium Billing Reconciliation | COBOL, copybooks, batch processing |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.cbl`, `.cob`, `.copy`, `.cpy`, `.pco`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

# UiPath Estate

## Overview

Meridian Group's Finance and Procurement team uses this platform for **Invoice Exception Reconciliation**. The workflow covers: The attended robot compares invoice header totals to purchase-order receipts and queues mismatches for a human reviewer.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-934 | [`invoice_exception_reconciliation`](./applications/invoice_exception_reconciliation/) | Finance and Procurement | Invoice Exception Reconciliation | UiPath workflow, XAML, JSON configuration |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.config`, `.json`, `.xaml`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. The XAML workflow has not been verified in UiPath Studio.

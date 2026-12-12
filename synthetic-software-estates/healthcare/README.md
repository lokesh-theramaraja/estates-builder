# Healthcare EDI Estate

## Overview

Meridian Group's Healthcare and Life Sciences team uses this platform for **Eligibility and Claims Exchange**. The workflow covers: The exchange prepares synthetic X12 eligibility, claim-status, referral-authorization, and provider-billing transactions for partner routing.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-913 | [`eligibility_and_claims_exchange`](./applications/eligibility_and_claims_exchange/) | Healthcare and Life Sciences | Eligibility and Claims Exchange | ASC X12 transaction-set examples |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

The application contains meaningful workflow-specific files with these requested suffixes: `.270`, `.271`, `.276`, `.277`, `.278`, `.810`.

## Security, Data, and Limitations

All examples use synthetic data. Apply least-privilege roles, externalize secrets, and retain an auditable correlation identifier. Native vendor packaging or compilation is not claimed.

# APP-212 - Account Reconciliation

## Overview

Runs general-ledger reconciliation after the end-of-day close completes.

## Technology

- AutoSys Workload Automation
- JIL command job
- Banking operations batch

## Capabilities

- Depend on successful end-of-day processing
- Capture standard output and error streams separately
- Run the reconciliation utility

## Structure

- `account-reconcile.jil`: reconciliation command and dependency

## Configuration

Configure the script path, scheduler owner, output dataset paths, and retention controls for the destination environment.

## Limitations

The referenced reconciliation script and scheduler runtime are external and are not included.

# APP-211 - End-of-Day Close

## Overview

Schedules the banking end-of-day close window and provides a parent job for dependent ledger processing.

## Technology

- AutoSys Workload Automation
- JIL job definition
- Banking batch operations

## Capabilities

- Define the close control box
- Raise an alarm on box failure
- Gate dependent reconciliation jobs on close completion

## Structure

- `eod-close.jil`: end-of-day control box definition

## Configuration

Import the JIL into the target AutoSys instance after replacing the example owner with an approved service identity. Configure calendars and alerts in the scheduler environment.

## Limitations

The control box is a representative JIL fragment and does not define the complete bank close workflow or a deployable scheduler environment.

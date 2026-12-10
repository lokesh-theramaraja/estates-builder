# APP-322 - Audit Export

## Overview

Provides a REXX batch entry point for exporting an audit date range.

## Technology

- IBM mainframe REXX
- Exec script (`.exec`)
- Mainframe dataset allocation

## Capabilities

- Require start and end date arguments
- Allocate an audit output dataset
- Report completion to the job log

## Structure

- `export_audit.exec`: date-range validation and output allocation

## Configuration

Configure the dataset name, allocation attributes, and authorized audit source for the target z/OS environment.

## Limitations

The script does not read audit records, validate date formats, write output records, or release allocated resources.

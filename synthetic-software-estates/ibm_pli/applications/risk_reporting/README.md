# APP-302 - Risk Reporting

## Overview

Illustrates a PL/I exposure threshold check for a banking risk report.

## Technology

- IBM PL/I
- PL/I source (`.pli`)
- Mainframe batch reporting

## Capabilities

- Compare customer exposure to an illustrative limit
- Emit a high-exposure or within-limit result

## Structure

- `RISKEXP.pli`: exposure threshold logic

## Configuration

Compile with the target PL/I toolchain and provide exposure from an approved customer risk source.

## Limitations

The input exposure is not loaded in this fragment; aggregation, currency conversion, audit, and report output are not implemented.

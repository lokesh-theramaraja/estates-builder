# APP-251 - Finance Reporting

## Overview

Produces a profit-center summary from a finance fact source for a selected reporting date.

## Technology

- FOCUS report request (`.fex`)
- FOCUS master metadata (`.foc`)
- Mainframe business intelligence

## Capabilities

- Aggregate ledger amounts by company and profit center
- Filter report rows by posting date
- Describe fields and display formats in the master file

## Structure

- `profit-center.fex`: report request and output format
- `gl_fact.foc`: fact-source field metadata

## Configuration

Bind the report to an authorized `GL_FACT` source and supply the report date using the FOCUS environment's supported parameter mechanism.

## Limitations

The query is a representative FOCUS fragment. Source connectivity, access control, reconciliation, and BI runtime deployment are not configured.

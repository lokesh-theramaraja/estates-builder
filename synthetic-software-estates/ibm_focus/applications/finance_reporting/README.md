# APP-251 - Finance Reporting

## About Repo

- **Description:** Produces a profit-center summary from a finance fact source for a selected reporting date.
- **Lines of code:** 12 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.57 KiB (1,607 bytes; application directory footprint).
- **File types:** `.fex`, `.foc`, `.md`.
- **PII/PCI/other sensitive data:** General-ledger amounts, company identifiers, profit centers, and reporting dates are confidential business data. The report definitions contain no direct customer PII or payment-card records.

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

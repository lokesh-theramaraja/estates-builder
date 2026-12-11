# APP-302 - Risk Reporting

## About Repo

- **Description:** Performs a PL/I exposure threshold check for a banking risk report.
- **Lines of code:** 8 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.14 KiB (1,169 bytes; application directory footprint).
- **File types:** `.md`, `.pli`.
- **PII/PCI/other sensitive data:** Customer exposure and risk thresholds are sensitive financial data. The source contains no populated customer records or payment-card data.

## Overview

Performs a PL/I exposure threshold check for a banking risk report.

## Technology

- IBM PL/I
- PL/I source (`.pli`)
- Mainframe batch reporting

## Capabilities

- Compare customer exposure to a configured exposure limit
- Emit a high-exposure or within-limit result

## Structure

- `RISKEXP.pli`: exposure threshold logic

## Configuration

Compile with the target PL/I toolchain and provide exposure from an approved customer risk source.

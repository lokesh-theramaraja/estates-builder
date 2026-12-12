# APP-332 - Secure Data Feed

## About Repo

- **Description:** Copies an inbound enterprise data file to an outbound batch dataset using a standard z/OS utility.
- **Lines of code:** 28 production source LOC (nonblank, non-comment lines across `.jcl`, `.ctl`, `.prc`, and `.proc`; tests excluded).
- **Repo size:** 1.95 KiB (1,992 bytes; exact application directory footprint).
- **File types:** `.ctl`, `.jcl`, `.md`, `.prc`, `.proc`.
- **PII/PCI/other sensitive data:** Inbound/outbound dataset names and feed contents may contain confidential enterprise data. The job definition contains no populated PII or payment-card records.

## Overview

Copies an inbound enterprise data file to an outbound batch dataset using a standard z/OS utility.

## Technology

- IBM z/OS JCL
- IEBGENER
- Sequential datasets

## Capabilities

- Read the inbound dataset
- Write a separate outbound dataset
- Use a simple utility step suitable for scheduler invocation

## Structure

- `DATAFEED.jcl`: IEBGENER copy job

## Configuration

Set approved dataset names, dispositions, DCB attributes, and RACF access controls before submission.

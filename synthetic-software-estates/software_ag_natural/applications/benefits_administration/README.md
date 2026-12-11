# APP-282 - Benefits Administration

## About Repo

- **Description:** Validates a benefits request amount and calls a Natural subprogram for an eligibility result.
- **Lines of code:** 8 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.32 KiB (1,350 bytes; application directory footprint).
- **File types:** `.md`, `.nsp`, `.nss`.
- **PII/PCI/other sensitive data:** Benefit amounts and eligibility outcomes are sensitive personal financial data. The source contains no populated beneficiary or payment-card records.

## Overview

Validates a benefits request amount and calls a Natural subprogram for an eligibility result.

## Technology

- Software AG Natural
- Natural subprogram (`.nsp`)
- Natural subprogram call (`.nss`)

## Capabilities

- Reject negative benefit amounts
- Delegate eligibility evaluation to `BNF-ELIGIBILITY`
- Separate request validation from eligibility logic

## Structure

- `benefit.nsp`: request amount validation
- `benefit.nss`: eligibility subprogram invocation

## Configuration

Define the request/result data areas and provide the `BNF-ELIGIBILITY` subprogram in the target Natural library.

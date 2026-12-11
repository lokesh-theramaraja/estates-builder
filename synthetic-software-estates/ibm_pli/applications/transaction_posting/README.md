# APP-301 - Transaction Posting

## About Repo

- **Description:** Provides a PL/I transaction posting entry point and a shared transaction record layout.
- **Lines of code:** 13 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.52 KiB (1,556 bytes; application directory footprint).
- **File types:** `.inc`, `.md`, `.pl1`.
- **PII/PCI/other sensitive data:** Account and transaction identifiers, amounts, and posting status are sensitive financial data. The source contains no populated customer or payment-card records.

## Overview

Provides a PL/I transaction posting entry point and a shared transaction record layout.

## Technology

- IBM PL/I
- PL/I source (`.pl1`)
- Include member (`.inc`)

## Capabilities

- Represent transaction, account, amount, and status fields
- Reject zero-value postings in the posting flow
- Identify an accepted transaction in the program output

## Structure

- `POSTTXN.pl1`: transaction posting validation routine
- `TXNREC.inc`: common transaction record declaration

## Configuration

Compile using the target IBM PL/I compiler and include-member search path. Connect posting to the system's transaction manager and ledger service.

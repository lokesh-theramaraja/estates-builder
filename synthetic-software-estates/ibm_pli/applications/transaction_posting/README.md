# APP-301 - Transaction Posting

## Overview

Demonstrates a PL/I transaction posting entry point and a shared transaction record layout.

## Technology

- IBM PL/I
- PL/I source (`.pl1`)
- Include member (`.inc`)

## Capabilities

- Represent transaction, account, amount, and status fields
- Reject zero-value postings in the sample flow
- Identify an accepted transaction in the program output

## Structure

- `POSTTXN.pl1`: posting validation example
- `TXNREC.inc`: common transaction record declaration

## Configuration

Compile using the target IBM PL/I compiler and include-member search path. Connect posting to the system's transaction manager and ledger service.

## Limitations

The sample does not implement database updates, balancing, duplicate detection, transaction rollback, or complete PL/I error handling.

# APP-331 - Nightly Financial Close

## Overview

Defines a JCL job for calculating and validating a fictional banking general-ledger close.

## Technology

- IBM z/OS JCL
- Mainframe batch utilities and application programs
- Sequential datasets

## Capabilities

- Run ledger close calculation
- Read the daily ledger dataset
- Gate validation based on the calculation return code

## Structure

- `NIGHTCLOSE.jcl`: close calculation and validation job steps

## Configuration

Confirm program names, dataset allocation attributes, scheduler class, and retention policy with the target z/OS operations team.

## Limitations

The sample omits restart checkpoints, production GDG handling, security rules, and complete return-code policy.

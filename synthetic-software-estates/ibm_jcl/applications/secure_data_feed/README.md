# APP-332 - Secure Data Feed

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

## Limitations

The sample does not perform record validation, encryption, transfer, reconciliation, or restart/recovery handling.

# APP-312 - Patient Registration

## About Repo

- **Description:** Provides a PowerBuilder nonvisual validation object and registration window.
- **Lines of code:** 13 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.41 KiB (1,448 bytes; application directory footprint).
- **File types:** `.md`, `.sru`, `.srw`.
- **PII/PCI/other sensitive data:** Patient identifiers and registration details are sensitive health-related PII. The object definitions contain no populated patient or payment-card records.

## Overview

Provides a PowerBuilder nonvisual validation object and registration window.

## Technology

- SAP PowerBuilder
- User object export (`.sru`)
- Window export (`.srw`)

## Capabilities

- Validate a patient identifier for presence and expected length
- Provide a registration window entry point

## Structure

- `n_patient.sru`: patient identifier validation method
- `w_registration.srw`: patient registration window export

## Configuration

Import into a compatible PowerBuilder workspace and connect the objects to an approved patient master data service.

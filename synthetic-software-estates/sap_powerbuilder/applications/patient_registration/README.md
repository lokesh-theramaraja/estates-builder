# APP-312 - Patient Registration

## Overview

Provides a PowerBuilder nonvisual validation object and a window shell for patient registration.

## Technology

- SAP PowerBuilder
- User object export (`.sru`)
- Window export (`.srw`)

## Capabilities

- Validate a patient identifier for presence and expected length
- Provide a registration window entry point

## Structure

- `n_patient.sru`: patient identifier validation method
- `w_registration.srw`: registration window shell

## Configuration

Import into a compatible PowerBuilder workspace and connect the objects to an approved patient master data service.

## Limitations

The sample does not include patient fields, persistence, duplicate detection, authentication, or complete object export metadata.

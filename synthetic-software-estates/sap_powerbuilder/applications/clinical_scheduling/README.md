# APP-311 - Clinical Scheduling

## About Repo

- **Description:** Defines a PowerBuilder DataWindow for viewing and maintaining appointment identifiers and timestamps.
- **Lines of code:** 9 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.50 KiB (1,540 bytes; application directory footprint).
- **File types:** `.md`, `.srd`, `.srm`.
- **PII/PCI/other sensitive data:** Appointment identifiers and timestamps are sensitive healthcare operations data and may be linkable to patients. No populated patient or payment-card records are included.

## Overview

Defines a PowerBuilder DataWindow for viewing and maintaining appointment identifiers and timestamps.

## Technology

- SAP PowerBuilder
- DataWindow export (`.srd`)
- PowerBuilder menu (`.srm`)

## Capabilities

- Represent appointment ID and timestamp columns
- Provide menu entries for new and existing appointments

## Structure

- `dw_appointments.srd`: appointment DataWindow definition
- `m_schedule.srm`: scheduling menu definition

## Configuration

Import the artefacts into a compatible PowerBuilder workspace and bind the DataWindow to the approved scheduling database transaction.

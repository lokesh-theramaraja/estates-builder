# APP-311 - Clinical Scheduling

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

## Limitations

The exports are minimal examples without a complete application target, database binding, conflict handling, or patient privacy controls.

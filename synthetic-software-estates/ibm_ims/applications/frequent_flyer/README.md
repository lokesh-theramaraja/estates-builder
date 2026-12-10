# APP-262 - Frequent Flyer

## Overview

Defines an IMS member record and program view for an airline loyalty service.

## Technology

- IMS DBD
- IMS PSB
- Mainframe hierarchical data

## Capabilities

- Define a loyalty-member segment with a unique member identifier
- Provide a program database view with update access

## Structure

- `LOYALTY.dbd`: member database segment definition
- `LOYALTY.psb`: database PCB and segment access

## Configuration

Generate and install IMS resources using the target subsystem's procedures. Coordinate member-key format with the reservation application.

## Limitations

Member balances, earn/redeem transactions, locking, and loyalty transaction programs are not included.

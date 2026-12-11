# APP-262 - Frequent Flyer

## About Repo

- **Description:** Defines an IMS member record and program view for an airline loyalty service.
- **Lines of code:** 6 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.30 KiB (1,329 bytes; application directory footprint).
- **File types:** `.dbd`, `.md`, `.psb`.
- **PII/PCI/other sensitive data:** Loyalty-member identifiers and balances are sensitive, linkable customer data. Database definitions contain no populated member or payment-card records.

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

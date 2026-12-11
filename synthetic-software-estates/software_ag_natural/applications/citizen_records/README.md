# APP-281 - Citizen Records

## About Repo

- **Description:** Provides a Natural inquiry flow for retrieving a government citizen record by its identifier.
- **Lines of code:** 12 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.40 KiB (1,438 bytes; application directory footprint).
- **File types:** `.md`, `.nat`, `.nsn`.
- **PII/PCI/other sensitive data:** Citizen identifiers, names, and lifecycle status are PII. The inquiry and screen definitions contain no populated citizen or payment-card records.

## Overview

Provides a Natural inquiry flow for retrieving a government citizen record by its identifier.

## Technology

- Software AG Natural
- Natural source (`.nat`)
- Natural screen map source (`.nsn`)

## Capabilities

- Require a citizen identifier before lookup
- Read citizen records through a logical view
- Display citizen name and lifecycle status

## Structure

- `citizen.nat`: record inquiry flow
- `citizen.nsn`: citizen identifier and name screen fields

## Configuration

Define the `CITIZEN-LD` data area and `CITIZEN-VIEW` in the target Natural environment and map the logical view to an authorized data source.

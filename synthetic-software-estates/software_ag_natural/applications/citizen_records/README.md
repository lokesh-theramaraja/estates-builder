# APP-281 - Citizen Records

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

## Limitations

Data definitions, authorization, error handling for missing records, and Natural runtime configuration are not included.

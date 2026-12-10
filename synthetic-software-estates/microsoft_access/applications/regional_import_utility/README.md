# APP-202 - Regional Import Utility

## Overview

Legacy departmental import database for staging regional partner files and tracking row-level reconciliation exceptions.

## Technology

- Microsoft Access `.mdb`
- Import batch, row, and exception tables
- Windows desktop administration

## Capabilities

- Record import batch metadata
- Stage incoming rows before acceptance
- Track failed rows for manual review

## Structure

- `import-job.mdb`: descriptor of the legacy database contents; not a native Access binary

## Configuration

Build or open the database with a compatible Microsoft Access installation. Validate source-file layouts and configure import mappings before operational use.

## Limitations

The `.mdb` file is a text descriptor only; no binary database, macros, or import automation has been generated.

# APP-271 - Case Management

## About Repo

- **Description:** Provides a JSF case-editing view with required summary input and a save navigation outcome.
- **Lines of code:** 13 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.69 KiB (1,730 bytes; application directory footprint).
- **File types:** `.md`, `.xhtml`, `.xml`.
- **PII/PCI/other sensitive data:** Case identifiers and summaries may contain confidential or personal information. The view and navigation definitions contain no populated case records or payment-card data.

## Overview

Provides a JSF case-editing view with required summary input and a save navigation outcome.

## Technology

- JavaServer Faces
- XHTML view
- Faces XML navigation configuration

## Capabilities

- Display case identifier
- Require a summary before submission
- Navigate to a case-list view on a saved outcome

## Structure

- `case.xhtml`: case edit view
- `faces-config.xml`: navigation rule

## Configuration

Deploy to a compatible Jakarta/Java EE JSF application server and provide the `caseBean` backing bean plus the destination view.

# APP-271 - Case Management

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

## Limitations

Backing bean, persistence, validation messages, authentication, and the case-list page are not included.

# APP-272 - Policy Portal

## About Repo

- **Description:** Defines a JSF page for presenting active enterprise policies to authenticated portal users.
- **Lines of code:** 7 production source LOC (nonblank, non-comment lines; tests excluded).
- **Repo size:** 1.44 KiB (1,479 bytes; application directory footprint).
- **File types:** `.jsf`, `.md`, `.xml`.
- **PII/PCI/other sensitive data:** Internal policy content and access context are confidential business information. The view definitions contain no personal or payment-card records.

## Overview

Defines a JSF page for presenting active enterprise policies to authenticated portal users.

## Technology

- JavaServer Faces
- JSF view (`.jsf`)
- XML web application descriptor

## Capabilities

- Use a policy backing bean as the source of active policies
- Set the policy page as the web application's welcome view

## Structure

- `policy.jsf`: policy listing view
- `web.xml`: application display name and welcome page

## Configuration

Deploy to a compatible JSF servlet container and register the `policyBean` backing bean and its data source.

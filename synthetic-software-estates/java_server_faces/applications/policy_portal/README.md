# APP-272 - Policy Portal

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

## Limitations

The view has no rendered columns or backing bean implementation; role authorization, policy history, and persistence are not included.

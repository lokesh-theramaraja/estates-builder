# ASP.NET Web Forms Estate

## Overview

Meridian Group's Human Resources team uses this platform for **Benefits Casework**. The workflow covers: HR caseworkers review employee benefit changes, validate effective dates, and publish a decision to the employee portal.

## Application Registry

| ID | Application | Domain | Business workflow | Technology |
|---|---|---|---|---|
| APP-904 | [`benefits_casework`](./applications/benefits_casework/) | Human Resources | Benefits Casework | C#, ASP.NET Web Forms |

## Platform Architecture

The application validates business requests at intake, records an explicit decision, and hands accepted/rejected outcomes to enterprise identity, event, and audit boundaries. The application README documents the entity model, code objects, and a Mermaid relationship graph.

## Required Artefacts

`benefits_casework` includes application-specific artifacts for every requested suffix: `.asax`, `.asax.cs`, `.ascx`, `.ascx.cs`, `.ascx.designer.cs`, `.ashx`, `.ashx.cs`, `.asmx`, `.asmx.cs`, `.aspx`, `.aspx.cs`, `.aspx.designer.cs`, `.aspx.vb`, `.browser`, `.config`, `.cs`, `.csproj`, `.css`, `.csx`, `.dbml`, `.edmx`, `.feature`, `.js`, `.master`, `.master.cs`, `.nuspec`, `.props`, `.pubxml`, `.resx`, `.settings`, `.sitemap`, `.skin`, `.sln`, `.sql`, `.svc`, `.svc.cs`, `.targets`, `.vb`, `.vbproj`, `.xsd`, `.yaml`, and `.yml`. The application README records each artifact's role and the compound suffixes used by ASP.NET code-behind files.

## Security and Data

The workflow uses Windows authentication, parameterized SQL, transactionally persisted audit events, and correlation IDs for request tracing. Employee identifiers, selected benefit plans, and case outcomes are sensitive HR data; restrict them to authorized employees and benefits staff.

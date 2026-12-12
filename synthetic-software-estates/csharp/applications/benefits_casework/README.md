# Benefits Casework

## About Repo

- **Application:** `benefits_casework` (`APP-904`), hosted on the `csharp` platform.
- **Lines of code:** 675 nonblank, non-comment lines across C#, Visual Basic, JavaScript, C# script, and SQL source files.
- **Repo size:** 60,021 bytes (58.6 KiB; includes application files and this README).
- **Programming languages/platform:** C#, Visual Basic, ASP.NET Web Forms, ASMX, WCF, SQL Server.
- **Code objects:** 49 application artifacts, excluding this README; the repository contains 50 files in total.
- **File types:** `.asax`, `.asax.cs`, `.ascx`, `.ascx.cs`, `.ascx.designer.cs`, `.ashx`, `.ashx.cs`, `.asmx`, `.asmx.cs`, `.aspx`, `.aspx.cs`, `.aspx.designer.cs`, `.aspx.vb`, `.browser`, `.config`, `.cs`, `.csproj`, `.css`, `.csx`, `.dbml`, `.edmx`, `.feature`, `.js`, `.master`, `.master.cs`, `.master.designer.cs`, `.md`, `.nuspec`, `.props`, `.pubxml`, `.resx`, `.settings`, `.sitemap`, `.skin`, `.sln`, `.sql`, `.svc`, `.svc.cs`, `.targets`, `.vb`, `.vbproj`, `.xsd`, `.yaml`, `.yml`.
- **PII/PCI/other sensitive data:** The workflow processes employee identifiers, benefit selections, request references, correlation IDs, and HR review outcomes. It does not process payment-card data. Access to requests and audit records is restricted to the authenticated workforce.

## Business

Benefits Casework lets eligible employees submit plan changes during open enrollment and routes each submission to HR for review. It rejects malformed employee identifiers, unsupported plans, and effective dates outside the configured window before recording a request. A successful submission is assigned a non-sensitive reference and starts in `PENDING_REVIEW`.

The primary users are employees and HR benefits caseworkers. HR supervisors review decisions, while support staff use the status endpoint to reconcile requests by reference and correlation identifier.

## Technical

- **Web experience:** ASP.NET Web Forms request and summary pages, a reusable plan selector, localized labels, client-side input feedback, and server-side validation.
- **Business services:** C# eligibility policy and workflow service; Visual Basic formatting for the enrollment-window summary.
- **Integration endpoints:** ASMX SOAP operations for eligibility preview and status retrieval, a WCF service contract for the same read operations, and a JSON handler for request status.
- **Persistence:** ADO.NET SQL Server repository. Request creation and its audit event are committed in one serializable transaction; a repeated request reference returns the original request only when its key benefit fields match.
- **Data model:** SQL Server DDL, LINQ-to-SQL mapping, Entity Framework mapping, and an XML request schema describe the plan, request, and audit records.
- **Operations:** Windows authentication, correlation IDs, server-side error logging, browser capabilities, Web Forms resources/themes, MSBuild properties/targets, a local publish profile, and an Azure Pipelines build definition.

## ER

```mermaid
erDiagram
    BENEFIT_PLAN ||--o{ BENEFIT_CHANGE_REQUEST : selected_for
    BENEFIT_CHANGE_REQUEST ||--o{ BENEFIT_DECISION_AUDIT : records
    BENEFIT_PLAN {
        string plan_code PK
        string display_name
        boolean is_active
    }
    BENEFIT_CHANGE_REQUEST {
        string reference PK
        string employee_id
        string plan_code FK
        date effective_date
        string correlation_id
        string status
        integer version
        datetime submitted_at_utc
    }
    BENEFIT_DECISION_AUDIT {
        integer audit_id PK
        string reference FK
        string actor_id
        string outcome
        string reason_code
        string correlation_id
        datetime occurred_at_utc
    }
```

Employee identity is held as an HR directory identifier; employee profile details remain in the enterprise HR system.

## Code Objects

- `BenefitsRequest.aspx` and its C# code-behind collect and validate a change request; `workflow_02.ascx` supplies the benefit-plan selector.
- `src/Domain/BenefitsPolicy.cs` evaluates plan and enrollment eligibility. `src/Services/BenefitsWorkflowService.cs` coordinates validated submissions and lookups.
- `src/Persistence/SqlBenefitsChangeRequestRepository.cs` uses parameterized SQL and a serializable transaction to persist each request and its initial audit event.
- `workflow_03.ashx` exposes a JSON status lookup. `workflow_04.asmx` and `services/BenefitsWorkflow.svc` expose SOAP/WCF read operations.
- `BenefitsSummary.aspx.vb` and `BenefitsPlanFormatter.vb` render the current enrollment window for the legacy HR summary experience.
- `database/BenefitsCasework.sql`, `BenefitsCasework.dbml`, `data/BenefitsCasework.edmx`, and `BenefitsChangeRequest.xsd` define storage and interchange contracts.
- `Web.config`, `Web.sitemap`, the resource/theme/browser files, and the solution/project/build files provide runtime and delivery configuration.

## Enterprise Graph

```mermaid
flowchart LR
    Employee[Employee] --> Portal[Benefits Casework Web Forms]
    HR[HR Benefits Caseworker] --> Portal
    Portal --> Directory[Enterprise Windows Identity]
    Portal --> Workflow[Eligibility and Request Workflow]
    Workflow --> SQL[(Benefits SQL Server)]
    Workflow --> Status[ASMX / WCF / JSON Status Interfaces]
    SQL --> Audit[HR Decision Audit]
    Portal --> Ops[Application Trace and Operations]
```

Windows authentication supplies workforce identity. The SQL Server stores requests and audit events, while the enterprise HR directory remains authoritative for employee profiles and eligibility status.

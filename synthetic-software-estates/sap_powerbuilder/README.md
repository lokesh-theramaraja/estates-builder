# HarborCare PowerBuilder Estate

SAP PowerBuilder client-server estate for healthcare scheduling and patient registration. Artefacts include data windows, menus, structures, and application objects.

## Application Registry

| ID | Application | Domain | Technology |
|---|---|---|---|
| APP-311 | Clinical Scheduling | Healthcare | PowerBuilder |
| APP-312 | Patient Registration | Healthcare | PowerBuilder |
| APP-715 | Outpatient Referral Coordination | Healthcare and Life Sciences | SAP PowerBuilder, DataWindow, SQL Server, HL7/FHIR gateway |

## Platform Notes

Clinical Scheduling defines appointment DataWindow and menu artefacts. Patient Registration provides an identifier validation object and a window shell. Import into a compatible PowerBuilder workspace and connect to approved healthcare data services.

## Enterprise Context

**Business purpose:** Tracks referral completeness, triage priority, appointment offers and provider handoff.

**Functional areas:** Referral intake and validation, Clinical triage queue, Appointment offer and acceptance, Provider handoff and audit.

**Enterprise dependencies:** SAS clinical quality analytics, SharePoint service requests.

prompt -- Northstar Facilities Maintenance Workbench
prompt -- Application 410, compatibility mode 23.2
prompt -- Authentication: enterprise identity provider
prompt -- Authorization: facilities_clerk, facilities_manager, safety_officer
prompt -- Page 10: request intake; validates asset ownership and due date
prompt -- Page 20: triage queue; filters by service impact and open age
prompt -- Page 30: work order; assigns approved contractor and safety plan
prompt -- Page 40: inspection closeout; requires pass result and manager authority
prompt -- Page 90: audit search; masks internal notes for read-only roles
prompt -- Shared components: facility asset LOV, state badges, reason-code list
prompt -- Processes run with bind variables and server-side authorization
prompt -- File upload storage is private; never publish evidence URLs
prompt -- Maintain transaction boundary around state change and audit insert
prompt -- Retry policy: no automatic replay of state-changing page processes

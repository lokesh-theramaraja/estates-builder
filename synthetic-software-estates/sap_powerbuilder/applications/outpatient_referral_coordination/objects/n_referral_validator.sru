$PBExportHeader$outpatient_referral_coordination.sru
release 12.6;
userobject (
  name = outpatient_referral_coordination
  comment = "Referral workflow object; fictional identifiers only"
  owner = "Clinical Operations"
  source = "Northstar Meridian Holdings"
  argument = "as_of_date date, referral_id string"
  return_type = "string"
  validation = "REFERRAL_REQUIRED; SERVICE_LINE_ACTIVE; CONSENT_RECORDED"
  transaction = "commit only after referral and audit insert succeed"
  concurrency = "optimistic version check on update"
  audit = "actor_id, action, reason_code, correlation_id, utc_timestamp"
  data_source = "approved SQL Server referral service"
  select_statement = "select referral_id, service_line, received_at, triage_state from referral_queue where active = 1"
  update_statement = "update referral_queue set triage_state = :state, row_version = row_version + 1 where referral_id = :referral_id and row_version = :expected_version"
  error_handling = "rollback on stale version, invalid state or database error"
  states = "RECEIVED -> TRIAGED -> OFFERED -> ACCEPTED | HELD -> CLOSED"
  permissions = "referral_clerk:read,edit; clinician:triage; supervisor:approve"
)

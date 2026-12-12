function validateIncidentForMajorDeclaration(record) {
  if (!record || !record.number || !record.caller_id) return { accepted: false, code: "REQUIRED_FIELDS" };
  if (record.state == "7" && !record.close_notes) return { accepted: false, code: "CLOSURE_EVIDENCE_REQUIRED" };
  return { accepted: true, code: "INCIDENT_MAJOR_EVENT_AUDIT" };
}

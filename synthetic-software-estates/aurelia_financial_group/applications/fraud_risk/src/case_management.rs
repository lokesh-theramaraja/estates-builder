use std::collections::HashMap;
use std::sync::Mutex;
use std::time::SystemTime;

#[derive(Debug, Clone, Copy, PartialEq, Eq)]
pub enum CaseStatus {
    Open,
    Assigned,
    UnderReview,
    Escalated,
    Approved,
    Declined,
    Closed,
}

#[derive(Debug, Clone, Copy, PartialEq, Eq)]
pub enum AnalystDecision {
    Approve,
    Decline,
    Escalate,
}

#[derive(Debug, Clone, PartialEq, Eq)]
pub struct ReviewCase {
    pub case_id: String,
    pub subject_type: String,
    pub subject_ref: String,
    pub correlation_id: String,
    pub reason_codes: Vec<String>,
    pub status: CaseStatus,
    pub assigned_to: Option<String>,
    pub created_at: SystemTime,
    pub updated_at: SystemTime,
    pub due_at: SystemTime,
    pub version: u64,
}

#[derive(Debug, Clone, PartialEq, Eq)]
pub struct CaseEvent {
    pub case_id: String,
    pub actor: String,
    pub action: String,
    pub note: String,
    pub occurred_at: SystemTime,
    pub case_version: u64,
}

#[derive(Debug, Clone, PartialEq, Eq)]
pub struct CaseQuery {
    pub status: Option<CaseStatus>,
    pub assigned_to: Option<String>,
    pub subject_type: Option<String>,
    pub due_before: Option<SystemTime>,
    pub limit: usize,
}

#[derive(Debug, Clone, PartialEq, Eq, Default)]
pub struct QueueSummary {
    pub open: usize,
    pub assigned: usize,
    pub under_review: usize,
    pub escalated: usize,
    pub overdue: usize,
}

#[derive(Debug)]
pub struct CaseManager {
    cases: Mutex<HashMap<String, ReviewCase>>,
    events: Mutex<Vec<CaseEvent>>,
    maximum_events: usize,
}

impl CaseManager {
    pub fn new(maximum_events: usize) -> Result<Self, String> {
        if maximum_events == 0 || maximum_events > 1_000_000 {
            return Err("CASE_EVENT_CAPACITY_INVALID".into());
        }
        Ok(Self {
            cases: Mutex::new(HashMap::new()),
            events: Mutex::new(Vec::new()),
            maximum_events,
        })
    }

    pub fn create_case(
        &self,
        case_id: String,
        subject_type: String,
        subject_ref: String,
        correlation_id: String,
        reason_codes: Vec<String>,
        due_at: SystemTime,
        now: SystemTime,
    ) -> Result<ReviewCase, String> {
        validate_case_fields(
            &case_id,
            &subject_type,
            &subject_ref,
            &correlation_id,
            &reason_codes,
        )?;
        if due_at <= now {
            return Err("CASE_DUE_TIME_MUST_BE_IN_FUTURE".into());
        }
        let mut cases = self
            .cases
            .lock()
            .map_err(|_| "CASE_STORE_UNAVAILABLE".to_string())?;
        if cases.contains_key(&case_id) {
            return Err("CASE_ALREADY_EXISTS".into());
        }
        let case = ReviewCase {
            case_id: case_id.clone(),
            subject_type,
            subject_ref,
            correlation_id,
            reason_codes,
            status: CaseStatus::Open,
            assigned_to: None,
            created_at: now,
            updated_at: now,
            due_at,
            version: 1,
        };
        cases.insert(case_id.clone(), case.clone());
        drop(cases);
        self.append_event(CaseEvent {
            case_id,
            actor: "risk-engine".into(),
            action: "CASE_CREATED".into(),
            note: "Assessment requires analyst review".into(),
            occurred_at: now,
            case_version: 1,
        })?;
        Ok(case)
    }

    pub fn assign(
        &self,
        case_id: &str,
        analyst: &str,
        expected_version: u64,
        actor: &str,
        now: SystemTime,
    ) -> Result<ReviewCase, String> {
        validate_actor(analyst)?;
        validate_actor(actor)?;
        self.update_case(case_id, expected_version, now, "CASE_ASSIGNED", actor, |case| {
            if !matches!(case.status, CaseStatus::Open | CaseStatus::Assigned | CaseStatus::Escalated) {
                return Err("CASE_CANNOT_BE_ASSIGNED_IN_CURRENT_STATE".into());
            }
            case.assigned_to = Some(analyst.to_string());
            case.status = CaseStatus::Assigned;
            Ok(format!("Assigned to {analyst}"))
        })
    }

    pub fn begin_review(
        &self,
        case_id: &str,
        analyst: &str,
        expected_version: u64,
        now: SystemTime,
    ) -> Result<ReviewCase, String> {
        validate_actor(analyst)?;
        self.update_case(case_id, expected_version, now, "REVIEW_STARTED", analyst, |case| {
            if case.status != CaseStatus::Assigned || case.assigned_to.as_deref() != Some(analyst) {
                return Err("CASE_MUST_BE_ASSIGNED_TO_REVIEWER".into());
            }
            case.status = CaseStatus::UnderReview;
            Ok("Analyst began review".into())
        })
    }

    pub fn decide(
        &self,
        case_id: &str,
        analyst: &str,
        expected_version: u64,
        decision: AnalystDecision,
        note: &str,
        now: SystemTime,
    ) -> Result<ReviewCase, String> {
        validate_actor(analyst)?;
        validate_note(note)?;
        let (action, next_status) = match decision {
            AnalystDecision::Approve => ("ANALYST_APPROVED", CaseStatus::Approved),
            AnalystDecision::Decline => ("ANALYST_DECLINED", CaseStatus::Declined),
            AnalystDecision::Escalate => ("CASE_ESCALATED", CaseStatus::Escalated),
        };
        self.update_case(case_id, expected_version, now, action, analyst, |case| {
            if case.status != CaseStatus::UnderReview
                || case.assigned_to.as_deref() != Some(analyst)
            {
                return Err("CASE_MUST_BE_UNDER_REVIEW_BY_ACTOR".into());
            }
            case.status = next_status;
            Ok(note.to_string())
        })
    }

    pub fn close_escalated(
        &self,
        case_id: &str,
        supervisor: &str,
        expected_version: u64,
        note: &str,
        now: SystemTime,
    ) -> Result<ReviewCase, String> {
        validate_actor(supervisor)?;
        validate_note(note)?;
        self.update_case(case_id, expected_version, now, "ESCALATION_CLOSED", supervisor, |case| {
            if case.status != CaseStatus::Escalated {
                return Err("ONLY_ESCALATED_CASES_CAN_BE_CLOSED".into());
            }
            case.status = CaseStatus::Closed;
            Ok(note.to_string())
        })
    }

    pub fn get(&self, case_id: &str) -> Result<ReviewCase, String> {
        self.cases
            .lock()
            .map_err(|_| "CASE_STORE_UNAVAILABLE".to_string())?
            .get(case_id)
            .cloned()
            .ok_or_else(|| "CASE_NOT_FOUND".into())
    }

    pub fn list(&self, query: CaseQuery) -> Result<Vec<ReviewCase>, String> {
        if query.limit == 0 || query.limit > 500 {
            return Err("CASE_QUERY_LIMIT_INVALID".into());
        }
        let cases = self
            .cases
            .lock()
            .map_err(|_| "CASE_STORE_UNAVAILABLE".to_string())?;
        let mut result: Vec<ReviewCase> = cases
            .values()
            .filter(|case| query.status.map(|status| case.status == status).unwrap_or(true))
            .filter(|case| {
                query
                    .assigned_to
                    .as_deref()
                    .map(|analyst| case.assigned_to.as_deref() == Some(analyst))
                    .unwrap_or(true)
            })
            .filter(|case| {
                query
                    .subject_type
                    .as_deref()
                    .map(|subject_type| case.subject_type == subject_type)
                    .unwrap_or(true)
            })
            .filter(|case| {
                query
                    .due_before
                    .map(|due| case.due_at <= due)
                    .unwrap_or(true)
            })
            .cloned()
            .collect();
        result.sort_by_key(|case| case.created_at);
        result.truncate(query.limit);
        Ok(result)
    }

    pub fn history(&self, case_id: &str) -> Result<Vec<CaseEvent>, String> {
        self.get(case_id)?;
        let events = self
            .events
            .lock()
            .map_err(|_| "CASE_EVENT_STORE_UNAVAILABLE".to_string())?;
        Ok(events
            .iter()
            .filter(|event| event.case_id == case_id)
            .cloned()
            .collect())
    }

    pub fn queue_summary(&self, now: SystemTime) -> Result<QueueSummary, String> {
        let cases = self
            .cases
            .lock()
            .map_err(|_| "CASE_STORE_UNAVAILABLE".to_string())?;
        let mut summary = QueueSummary::default();
        for case in cases.values() {
            match case.status {
                CaseStatus::Open => summary.open += 1,
                CaseStatus::Assigned => summary.assigned += 1,
                CaseStatus::UnderReview => summary.under_review += 1,
                CaseStatus::Escalated => summary.escalated += 1,
                CaseStatus::Approved | CaseStatus::Declined | CaseStatus::Closed => {}
            }
            if case.due_at < now
                && matches!(
                    case.status,
                    CaseStatus::Open | CaseStatus::Assigned | CaseStatus::UnderReview | CaseStatus::Escalated
                )
            {
                summary.overdue += 1;
            }
        }
        Ok(summary)
    }

    fn update_case<F>(
        &self,
        case_id: &str,
        expected_version: u64,
        now: SystemTime,
        action: &str,
        actor: &str,
        update: F,
    ) -> Result<ReviewCase, String>
    where
        F: FnOnce(&mut ReviewCase) -> Result<String, String>,
    {
        let mut cases = self
            .cases
            .lock()
            .map_err(|_| "CASE_STORE_UNAVAILABLE".to_string())?;
        let case = cases
            .get_mut(case_id)
            .ok_or_else(|| "CASE_NOT_FOUND".to_string())?;
        if case.version != expected_version {
            return Err("CASE_VERSION_CONFLICT".into());
        }
        let note = update(case)?;
        case.updated_at = now;
        case.version += 1;
        let updated = case.clone();
        drop(cases);
        self.append_event(CaseEvent {
            case_id: case_id.to_string(),
            actor: actor.to_string(),
            action: action.to_string(),
            note,
            occurred_at: now,
            case_version: updated.version,
        })?;
        Ok(updated)
    }

    fn append_event(&self, event: CaseEvent) -> Result<(), String> {
        let mut events = self
            .events
            .lock()
            .map_err(|_| "CASE_EVENT_STORE_UNAVAILABLE".to_string())?;
        if events.len() == self.maximum_events {
            events.remove(0);
        }
        events.push(event);
        Ok(())
    }
}

fn validate_case_fields(
    case_id: &str,
    subject_type: &str,
    subject_ref: &str,
    correlation_id: &str,
    reason_codes: &[String],
) -> Result<(), String> {
    validate_identifier(case_id, "CASE_ID_INVALID")?;
    validate_identifier(subject_ref, "SUBJECT_REFERENCE_INVALID")?;
    validate_identifier(correlation_id, "CORRELATION_ID_INVALID")?;
    if subject_type != "PAYMENT" && subject_type != "LOAN" {
        return Err("SUBJECT_TYPE_INVALID".into());
    }
    if reason_codes.is_empty() || reason_codes.len() > 20 {
        return Err("REASON_CODES_INVALID".into());
    }
    if reason_codes.iter().any(|code| {
        code.is_empty()
            || code.len() > 64
            || !code
                .bytes()
                .all(|byte| byte.is_ascii_uppercase() || byte.is_ascii_digit() || byte == b'_')
    }) {
        return Err("REASON_CODE_FORMAT_INVALID".into());
    }
    Ok(())
}

fn validate_identifier(value: &str, error: &str) -> Result<(), String> {
    if value.trim().is_empty()
        || value.len() > 128
        || !value
            .bytes()
            .all(|byte| byte.is_ascii_alphanumeric() || b"._:-".contains(&byte))
    {
        return Err(error.into());
    }
    Ok(())
}

fn validate_actor(actor: &str) -> Result<(), String> {
    if actor.trim().is_empty() || actor.len() > 128 {
        return Err("ANALYST_ID_INVALID".into());
    }
    Ok(())
}

fn validate_note(note: &str) -> Result<(), String> {
    if note.trim().is_empty() || note.len() > 2_000 {
        return Err("CASE_NOTE_INVALID".into());
    }
    Ok(())
}

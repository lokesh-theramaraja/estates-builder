use crate::policy::{RiskEvaluation, RiskBand};
use std::collections::{BTreeMap, HashMap};
use std::sync::Mutex;
use std::time::SystemTime;

#[derive(Debug, Clone, PartialEq, Eq)]
pub struct DecisionAuditRecord {
    pub assessment_id: String,
    pub subject_type: String,
    pub subject_ref: String,
    pub correlation_id: String,
    pub decision: String,
    pub reason_code: String,
    pub score: u16,
    pub band: RiskBand,
    pub policy_version: String,
    pub assessed_at: SystemTime,
}

#[derive(Debug, Clone, PartialEq, Eq, Default)]
pub struct AuditSummary {
    pub total_assessments: usize,
    pub approvals: usize,
    pub reviews: usize,
    pub declines: usize,
    pub score_total: u64,
    pub by_reason: BTreeMap<String, usize>,
    pub by_policy_version: BTreeMap<String, usize>,
}

#[derive(Debug)]
pub struct DecisionAuditLog {
    capacity: usize,
    records: Mutex<Vec<DecisionAuditRecord>>,
    index: Mutex<HashMap<String, usize>>,
}

impl DecisionAuditLog {
    pub fn new(capacity: usize) -> Result<Self, String> {
        if capacity == 0 || capacity > 2_000_000 {
            return Err("AUDIT_CAPACITY_INVALID".into());
        }
        Ok(Self {
            capacity,
            records: Mutex::new(Vec::with_capacity(capacity.min(10_000))),
            index: Mutex::new(HashMap::new()),
        })
    }

    pub fn record(
        &self,
        assessment_id: String,
        subject_type: String,
        subject_ref: String,
        correlation_id: String,
        evaluation: &RiskEvaluation,
        assessed_at: SystemTime,
    ) -> Result<DecisionAuditRecord, String> {
        validate_audit_input(&assessment_id, &subject_type, &subject_ref, &correlation_id)?;
        if evaluation.score > 100 || evaluation.policy_version.trim().is_empty() {
            return Err("DECISION_AUDIT_EVALUATION_INVALID".into());
        }
        let record = DecisionAuditRecord {
            assessment_id: assessment_id.clone(),
            subject_type,
            subject_ref,
            correlation_id,
            decision: evaluation.decision.clone(),
            reason_code: evaluation.reason_code.clone(),
            score: evaluation.score,
            band: evaluation.band,
            policy_version: evaluation.policy_version.clone(),
            assessed_at,
        };
        let mut records = self
            .records
            .lock()
            .map_err(|_| "AUDIT_STORE_UNAVAILABLE".to_string())?;
        let mut index = self
            .index
            .lock()
            .map_err(|_| "AUDIT_INDEX_UNAVAILABLE".to_string())?;
        if let Some(position) = index.get(&assessment_id) {
            let existing = records
                .get(*position)
                .ok_or_else(|| "AUDIT_INDEX_INCONSISTENT".to_string())?;
            if existing == &record {
                return Ok(existing.clone());
            }
            return Err("ASSESSMENT_ID_REUSED_WITH_DIFFERENT_DECISION".into());
        }
        if records.len() == self.capacity {
            let removed = records.remove(0);
            index.remove(&removed.assessment_id);
            for position in index.values_mut() {
                *position = position.saturating_sub(1);
            }
        }
        let position = records.len();
        records.push(record.clone());
        index.insert(assessment_id, position);
        Ok(record)
    }

    pub fn list_for_subject(
        &self,
        subject_ref: &str,
        limit: usize,
    ) -> Result<Vec<DecisionAuditRecord>, String> {
        if subject_ref.trim().is_empty() {
            return Err("SUBJECT_REFERENCE_REQUIRED".into());
        }
        if limit == 0 || limit > 1_000 {
            return Err("AUDIT_QUERY_LIMIT_INVALID".into());
        }
        let records = self
            .records
            .lock()
            .map_err(|_| "AUDIT_STORE_UNAVAILABLE".to_string())?;
        Ok(records
            .iter()
            .rev()
            .filter(|record| record.subject_ref == subject_ref)
            .take(limit)
            .cloned()
            .collect())
    }

    pub fn summarize(
        &self,
        from_inclusive: SystemTime,
        to_exclusive: SystemTime,
    ) -> Result<AuditSummary, String> {
        if from_inclusive >= to_exclusive {
            return Err("AUDIT_TIME_RANGE_INVALID".into());
        }
        let records = self
            .records
            .lock()
            .map_err(|_| "AUDIT_STORE_UNAVAILABLE".to_string())?;
        let mut summary = AuditSummary::default();
        for record in records
            .iter()
            .filter(|record| record.assessed_at >= from_inclusive && record.assessed_at < to_exclusive)
        {
            summary.total_assessments += 1;
            summary.score_total += u64::from(record.score);
            match record.decision.as_str() {
                "APPROVE" => summary.approvals += 1,
                "REVIEW" => summary.reviews += 1,
                "DECLINE" => summary.declines += 1,
                _ => return Err("AUDIT_RECORD_DECISION_INVALID".into()),
            }
            *summary.by_reason.entry(record.reason_code.clone()).or_default() += 1;
            *summary
                .by_policy_version
                .entry(record.policy_version.clone())
                .or_default() += 1;
        }
        Ok(summary)
    }

    pub fn prune_before(&self, before: SystemTime) -> Result<usize, String> {
        let mut records = self
            .records
            .lock()
            .map_err(|_| "AUDIT_STORE_UNAVAILABLE".to_string())?;
        let before_count = records.len();
        records.retain(|record| record.assessed_at >= before);
        let removed = before_count - records.len();
        let mut index = self
            .index
            .lock()
            .map_err(|_| "AUDIT_INDEX_UNAVAILABLE".to_string())?;
        index.clear();
        for (position, record) in records.iter().enumerate() {
            index.insert(record.assessment_id.clone(), position);
        }
        Ok(removed)
    }

    pub fn len(&self) -> Result<usize, String> {
        self.records
            .lock()
            .map(|records| records.len())
            .map_err(|_| "AUDIT_STORE_UNAVAILABLE".to_string())
    }

    pub fn is_empty(&self) -> Result<bool, String> {
        self.len().map(|length| length == 0)
    }
}

fn validate_audit_input(
    assessment_id: &str,
    subject_type: &str,
    subject_ref: &str,
    correlation_id: &str,
) -> Result<(), String> {
    for (value, error) in [
        (assessment_id, "ASSESSMENT_ID_INVALID"),
        (subject_ref, "SUBJECT_REFERENCE_INVALID"),
        (correlation_id, "CORRELATION_ID_INVALID"),
    ] {
        if value.trim().is_empty() || value.len() > 128 {
            return Err(error.into());
        }
    }
    if subject_type != "PAYMENT" && subject_type != "LOAN" {
        return Err("SUBJECT_TYPE_INVALID".into());
    }
    Ok(())
}

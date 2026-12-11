use crate::case_management::CaseManager;
use crate::decision_audit::{DecisionAuditLog, DecisionAuditRecord};
use crate::policy::{PolicyEntry, RiskEvaluation, RiskPolicy};
use crate::policy_registry::PolicyRegistry;
use crate::velocity::{VelocityEvent, VelocitySnapshot, VelocityTracker};
use crate::AssessmentRequest;
use std::sync::atomic::{AtomicU64, Ordering};
use std::sync::Arc;
use std::time::{Duration, SystemTime};

#[derive(Debug, Clone, PartialEq, Eq)]
pub struct OperationalDecision {
    pub assessment_id: String,
    pub evaluation: RiskEvaluation,
    pub review_case_id: Option<String>,
    pub velocity: VelocitySnapshot,
}

#[derive(Debug)]
pub struct RiskDecisionService {
    policies: Arc<PolicyRegistry>,
    velocity: Arc<VelocityTracker>,
    cases: Arc<CaseManager>,
    audit: Arc<DecisionAuditLog>,
    sequence: AtomicU64,
}

impl RiskDecisionService {
    pub fn new(
        policy: RiskPolicy,
        velocity: Arc<VelocityTracker>,
        cases: Arc<CaseManager>,
        audit: Arc<DecisionAuditLog>,
    ) -> Result<Self, String> {
        let policies = Arc::new(PolicyRegistry::new());
        policies.register(
            policy.version.clone(),
            "Active sample risk policy".into(),
            "Initial explainable ruleset for the synthetic bank.".into(),
            policy.thresholds.clone(),
            SystemTime::UNIX_EPOCH,
        )?;
        policies.activate(&policy.version, SystemTime::UNIX_EPOCH)?;
        Ok(Self {
            policies,
            velocity,
            cases,
            audit,
            sequence: AtomicU64::new(1),
        })
    }

    pub fn sample() -> Result<Self, String> {
        let velocity = Arc::new(VelocityTracker::new(Duration::from_secs(30 * 86_400), 10_000)?);
        let cases = Arc::new(CaseManager::new(100_000)?);
        let audit = Arc::new(DecisionAuditLog::new(100_000)?);
        Self::new(
            RiskPolicy::new("sample-2026-01", Default::default())?,
            velocity,
            cases,
            audit,
        )
    }

    pub fn observe(&self, event: VelocityEvent, now: SystemTime) -> Result<(), String> {
        self.velocity.record(event, now)
    }

    pub fn evaluate(
        &self,
        request: &AssessmentRequest,
        now: SystemTime,
    ) -> Result<OperationalDecision, String> {
        validate_assessment_request(request)?;
        let velocity = self.velocity.snapshot(&request.subject_id, &request.currency, now)?;
        let mut enriched = request.clone();
        enriched.recent_failed_attempts = enriched
            .recent_failed_attempts
            .max(velocity.failed_authentications_last_hour.min(u8::MAX as usize) as u8);
        let policy = self.policies.active()?.policy;
        let evaluation = policy.evaluate(&enriched);
        let assessment_id = format!(
            "risk-{}",
            self.sequence.fetch_add(1, Ordering::Relaxed)
        );
        self.audit.record(
            assessment_id.clone(),
            request.subject_type.clone(),
            request.subject_id.clone(),
            request.correlation_id.clone(),
            &evaluation,
            now,
        )?;
        let review_case_id = if evaluation.review_required {
            let case_id = format!("case-{}", assessment_id);
            self.cases.create_case(
                case_id.clone(),
                request.subject_type.clone(),
                request.subject_id.clone(),
                request.correlation_id.clone(),
                collect_reasons(&evaluation),
                now + Duration::from_secs(24 * 60 * 60),
                now,
            )?;
            Some(case_id)
        } else {
            None
        };
        Ok(OperationalDecision {
            assessment_id,
            evaluation,
            review_case_id,
            velocity,
        })
    }

    pub fn install_policy(&self, policy: RiskPolicy, now: SystemTime) -> Result<(), String> {
        if policy.version.trim().is_empty() {
            return Err("POLICY_VERSION_INVALID".into());
        }
        self.policies.register(
            policy.version.clone(),
            format!("Risk policy {}", policy.version),
            "Activated versioned risk ruleset.".into(),
            policy.thresholds,
            now,
        )?;
        self.policies.activate(&policy.version, now)?;
        Ok(())
    }

    pub fn current_policy(&self) -> Result<PolicyEntry, String> {
        self.policies.active()
    }

    pub fn case(&self, case_id: &str) -> Result<crate::case_management::ReviewCase, String> {
        self.cases.get(case_id)
    }

    pub fn case_history(
        &self,
        case_id: &str,
    ) -> Result<Vec<crate::case_management::CaseEvent>, String> {
        self.cases.history(case_id)
    }

    pub fn assign_case(
        &self,
        case_id: &str,
        analyst: &str,
        expected_version: u64,
        actor: &str,
        now: SystemTime,
    ) -> Result<crate::case_management::ReviewCase, String> {
        self.cases
            .assign(case_id, analyst, expected_version, actor, now)
    }

    pub fn audit_record(
        &self,
        subject_ref: &str,
        limit: usize,
    ) -> Result<Vec<DecisionAuditRecord>, String> {
        self.audit.list_for_subject(subject_ref, limit)
    }

    pub fn queue_summary(&self, now: SystemTime) -> Result<crate::case_management::QueueSummary, String> {
        self.cases.queue_summary(now)
    }

    pub fn pending_case_count(&self, now: SystemTime) -> Result<usize, String> {
        Ok(self.cases.queue_summary(now)?.open)
    }
}

fn validate_assessment_request(request: &AssessmentRequest) -> Result<(), String> {
    if request.subject_type != "PAYMENT" && request.subject_type != "LOAN" {
        return Err("INVALID_SUBJECT_TYPE".into());
    }
    if request.subject_id.trim().is_empty() || request.subject_id.len() > 128 {
        return Err("SUBJECT_REQUIRED".into());
    }
    if request.correlation_id.trim().len() < 8 || request.correlation_id.len() > 128 {
        return Err("CORRELATION_REQUIRED".into());
    }
    if request.amount_minor <= 0 {
        return Err("AMOUNT_MUST_BE_POSITIVE".into());
    }
    if request.currency.len() != 3 || !request.currency.bytes().all(|byte| byte.is_ascii_uppercase()) {
        return Err("INVALID_CURRENCY".into());
    }
    Ok(())
}

fn collect_reasons(evaluation: &RiskEvaluation) -> Vec<String> {
    let mut reasons: Vec<String> = evaluation
        .evidence
        .iter()
        .filter(|item| item.outcome != crate::policy::RuleOutcome::Pass)
        .map(|item| item.rule_code.clone())
        .collect();
    if reasons.is_empty() {
        reasons.push(evaluation.reason_code.clone());
    }
    reasons.sort();
    reasons.dedup();
    reasons
}

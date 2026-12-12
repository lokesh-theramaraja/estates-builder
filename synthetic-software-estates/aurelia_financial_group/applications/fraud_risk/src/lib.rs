pub mod case_management;
pub mod decision_audit;
pub mod policy;
pub mod risk_service;
pub mod velocity;

use serde::{Deserialize, Serialize};

#[derive(Debug, Clone, Deserialize)]
#[serde(rename_all = "camelCase")]
pub struct AssessmentRequest {
    pub subject_type: String,
    pub subject_id: String,
    pub amount_minor: i64,
    pub currency: String,
    pub correlation_id: String,
    #[serde(default)]
    pub account_age_days: u32,
    #[serde(default)]
    pub recent_failed_attempts: u8,
}

#[derive(Debug, Serialize, PartialEq)]
#[serde(rename_all = "camelCase")]
pub struct AssessmentDecision {
    pub decision: String,
    pub reason_code: String,
    pub review_required: bool,
    pub score: u16,
    pub risk_band: policy::RiskBand,
    pub policy_version: String,
    pub evidence: Vec<policy::RuleEvidence>,
}

pub fn assess(request: &AssessmentRequest) -> Result<AssessmentDecision, &'static str> {
    if request.subject_id.trim().is_empty() {
        return Err("SUBJECT_REQUIRED");
    }
    if request.subject_type != "PAYMENT" && request.subject_type != "LOAN" {
        return Err("INVALID_SUBJECT_TYPE");
    }
    if request.correlation_id.trim().len() < 8 {
        return Err("CORRELATION_REQUIRED");
    }
    if request.amount_minor <= 0 {
        return Err("AMOUNT_MUST_BE_POSITIVE");
    }
    if request.currency.len() != 3 || !request.currency.bytes().all(|b| b.is_ascii_uppercase()) {
        return Err("INVALID_CURRENCY");
    }
    let evaluation = policy::evaluate_with_default_policy(request);
    Ok(AssessmentDecision {
        decision: evaluation.decision,
        reason_code: evaluation.reason_code,
        review_required: evaluation.review_required,
        score: evaluation.score,
        risk_band: evaluation.band,
        policy_version: evaluation.policy_version,
        evidence: evaluation.evidence,
    })
}

#[cfg(test)]
mod tests {
    use super::*;
    use std::collections::HashSet;

    #[derive(Deserialize)]
    #[serde(rename_all = "camelCase")]
    struct CorpusScenario {
        scenario_id: String,
        channel: String,
        region: String,
        portfolio: String,
        expected_outcome: String,
        expected_reason: String,
        expected_score: Option<u16>,
        request: AssessmentRequest,
    }

    #[test]
    fn risk_scenario_corpus_matches_policy_decisions_and_rejections() {
        let corpus = include_str!("../testdata/risk_scenarios.jsonl");
        let rows: Vec<CorpusScenario> = corpus
            .lines()
            .map(|line| serde_json::from_str(line).expect("scenario row must be valid JSON"))
            .collect();
        assert!(rows.len() >= 2_500, "risk corpus must retain meaningful scale");
        let mut ids = HashSet::new();
        let mut accepted = 0;
        let mut rejected = 0;

        for row in &rows {
            assert!(ids.insert(&row.scenario_id), "duplicate scenario {}", row.scenario_id);
            assert!(row.scenario_id.starts_with("RSK-"));
            assert!(!row.channel.is_empty());
            assert!(row.region.len() == 2);
            assert!(matches!(row.portfolio.as_str(), "RETAIL" | "CONSUMER_LENDING"));
            match row.expected_outcome.as_str() {
                "REJECTED" => {
                    let error = assess(&row.request).expect_err("invalid request must be rejected");
                    assert_eq!(error, row.expected_reason, "{}", row.scenario_id);
                    rejected += 1;
                }
                expected => {
                    let result = assess(&row.request).expect("valid risk request must be assessed");
                    assert_eq!(result.decision, expected, "{}", row.scenario_id);
                    assert_eq!(result.reason_code, row.expected_reason, "{}", row.scenario_id);
                    assert_eq!(Some(result.score), row.expected_score);
                    assert!(!result.policy_version.is_empty());
                    assert!(!result.evidence.is_empty());
                    accepted += 1;
                }
            }
        }

        assert!(accepted > 1_500);
        assert!(rejected > 100);
        assert_eq!(ids.len(), rows.len());
    }

    fn request(amount_minor: i64, account_age_days: u32, failed: u8) -> AssessmentRequest {
        AssessmentRequest {
            subject_type: "PAYMENT".into(),
            subject_id: "pay-sample-1001".into(),
            amount_minor,
            currency: "USD".into(),
            correlation_id: "corr-sample-1001".into(),
            account_age_days,
            recent_failed_attempts: failed,
        }
    }

    #[test]
    fn ordinary_payment_is_approved() {
        assert_eq!(assess(&request(45_00, 365, 0)).unwrap().decision, "APPROVE");
    }

    #[test]
    fn new_account_high_value_requires_review() {
        let result = assess(&request(2_500_000, 5, 0)).unwrap();
        assert_eq!(result.decision, "REVIEW");
        assert!(result.review_required);
    }

    #[test]
    fn invalid_amount_is_rejected() {
        assert_eq!(assess(&request(0, 365, 0)).unwrap_err(), "AMOUNT_MUST_BE_POSITIVE");
    }

    #[test]
    fn invalid_subject_type_is_rejected() {
        let mut input = request(4_500, 365, 0);
        input.subject_type = "OTHER".into();
        assert_eq!(assess(&input).unwrap_err(), "INVALID_SUBJECT_TYPE");
    }

    #[test]
    fn policy_returns_explainable_review_and_decline_bands() {
        let policy = policy::RiskPolicy::new(
            "test-policy",
            policy::PolicyThresholds::default(),
        )
        .unwrap();
        let review = policy.evaluate(&request(2_500_000, 5, 0));
        assert_eq!(review.decision, "REVIEW");
        assert_eq!(review.band, policy::RiskBand::Elevated);
        assert!(review.evidence.iter().any(|rule| rule.rule_code == "HIGH_VALUE_NEW_ACCOUNT"));

        let decline = policy.evaluate(&request(5_000, 365, 5));
        assert_eq!(decline.decision, "DECLINE");
        assert!(decline.evidence.iter().any(|rule| rule.outcome == policy::RuleOutcome::Decline));
    }

    #[test]
    fn velocity_aggregates_currency_amounts_and_expires_old_events() {
        use std::time::{Duration, SystemTime};
        let now = SystemTime::UNIX_EPOCH + Duration::from_secs(2_000_000);
        let tracker = velocity::VelocityTracker::new(Duration::from_secs(86_400), 10).unwrap();
        for (currency, amount, offset, kind) in [
            ("USD", 4_500, 60, velocity::SignalKind::PaymentApproved),
            ("EUR", 9_000, 30, velocity::SignalKind::PaymentApproved),
            ("USD", 0, 10, velocity::SignalKind::AuthenticationFailed),
        ] {
            tracker.record(
                velocity::VelocityEvent {
                    subject_ref: "customer-77".into(),
                    occurred_at: now - Duration::from_secs(offset),
                    kind,
                    amount_minor: amount,
                    currency: currency.into(),
                    country_code: "US".into(),
                    device_ref: "device-a".into(),
                    counterparty_ref: "payee-1".into(),
                },
                now,
            ).unwrap();
        }
        let snapshot = tracker.snapshot("customer-77", "USD", now).unwrap();
        assert_eq!(snapshot.currency, "USD");
        assert_eq!(snapshot.amount_last_day_minor, 4_500);
        assert_eq!(snapshot.failed_authentications_last_hour, 1);
        assert_eq!(snapshot.distinct_countries_last_day, 1);
        assert_eq!(tracker.prune(now + Duration::from_secs(86_400)).unwrap(), 1);
    }

    #[test]
    fn review_case_requires_assignment_and_optimistic_version() {
        use std::time::{Duration, SystemTime};
        let now = SystemTime::UNIX_EPOCH + Duration::from_secs(2_000_000);
        let cases = case_management::CaseManager::new(100).unwrap();
        let created = cases.create_case(
            "case-1001".into(),
            "PAYMENT".into(),
            "payment-2001".into(),
            "corr-3001".into(),
            vec!["HIGH_VALUE_NEW_ACCOUNT".into()],
            now + Duration::from_secs(3_600),
            now,
        ).unwrap();
        assert!(cases.begin_review("case-1001", "analyst-a", created.version, now).is_err());
        let assigned = cases.assign(
            "case-1001", "analyst-a", created.version, "queue-manager", now,
        ).unwrap();
        assert!(cases.assign(
            "case-1001", "analyst-b", created.version, "queue-manager", now,
        ).is_err());
        let review = cases.begin_review(
            "case-1001", "analyst-a", assigned.version, now,
        ).unwrap();
        let decided = cases.decide(
            "case-1001",
            "analyst-a",
            review.version,
            case_management::AnalystDecision::Approve,
            "Evidence reviewed under the sample policy.",
            now,
        ).unwrap();
        assert_eq!(decided.status, case_management::CaseStatus::Approved);
        assert_eq!(cases.history("case-1001").unwrap().len(), 4);
    }

    #[test]
    fn policy_registry_activates_and_retires_versions() {
        use std::time::{Duration, SystemTime};
        let now = SystemTime::UNIX_EPOCH + Duration::from_secs(2_000_000);
        let registry = policy_registry::PolicyRegistry::new();
        registry.register(
            "v1".into(),
            "Initial rules".into(),
            "Initial policy version".into(),
            policy::PolicyThresholds::default(),
            now,
        ).unwrap();
        registry.register(
            "v2".into(),
            "Updated rules".into(),
            "Updated policy version".into(),
            policy::PolicyThresholds::default(),
            now,
        ).unwrap();
        registry.activate("v1", now).unwrap();
        registry.activate("v2", now + Duration::from_secs(1)).unwrap();
        assert_eq!(registry.active().unwrap().metadata.version, "v2");
        registry.retire("v2", now + Duration::from_secs(2)).unwrap();
        assert!(registry.active().is_err());
    }
}

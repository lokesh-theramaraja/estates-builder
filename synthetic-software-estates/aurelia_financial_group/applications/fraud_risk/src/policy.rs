use crate::AssessmentRequest;
use serde::Serialize;
use std::collections::BTreeSet;

#[derive(Debug, Clone, Copy, PartialEq, Eq, Serialize)]
#[serde(rename_all = "SCREAMING_SNAKE_CASE")]
pub enum RiskBand {
    Low,
    Guarded,
    Elevated,
    Severe,
}

#[derive(Debug, Clone, Copy, PartialEq, Eq, Serialize)]
#[serde(rename_all = "SCREAMING_SNAKE_CASE")]
pub enum RuleOutcome {
    Pass,
    Review,
    Decline,
}

#[derive(Debug, Clone, PartialEq, Eq, Serialize)]
#[serde(rename_all = "camelCase")]
pub struct RuleEvidence {
    pub rule_code: String,
    pub outcome: RuleOutcome,
    pub points: u16,
    pub explanation: String,
}

#[derive(Debug, Clone, PartialEq, Eq, Serialize)]
#[serde(rename_all = "camelCase")]
pub struct RiskEvaluation {
    pub decision: String,
    pub reason_code: String,
    pub score: u16,
    pub band: RiskBand,
    pub review_required: bool,
    pub policy_version: String,
    pub evidence: Vec<RuleEvidence>,
}

#[derive(Debug, Clone, PartialEq, Eq)]
pub struct PolicyThresholds {
    pub review_score: u16,
    pub decline_score: u16,
    pub high_value_minor: i64,
    pub new_account_days: u32,
    pub failed_attempt_review: u8,
    pub failed_attempt_decline: u8,
    pub maximum_payment_minor: i64,
    pub maximum_loan_minor: i64,
}

impl Default for PolicyThresholds {
    fn default() -> Self {
        Self {
            review_score: 35,
            decline_score: 75,
            high_value_minor: 2_000_000,
            new_account_days: 30,
            failed_attempt_review: 3,
            failed_attempt_decline: 5,
            maximum_payment_minor: 10_000_000,
            maximum_loan_minor: 50_000_000,
        }
    }
}

#[derive(Debug, Clone, PartialEq, Eq)]
pub struct RiskPolicy {
    pub version: String,
    pub thresholds: PolicyThresholds,
}

impl RiskPolicy {
    pub fn new(version: impl Into<String>, thresholds: PolicyThresholds) -> Result<Self, String> {
        let version = version.into();
        if version.trim().is_empty() || version.len() > 40 {
            return Err("POLICY_VERSION_INVALID".into());
        }
        if thresholds.review_score == 0
            || thresholds.decline_score <= thresholds.review_score
            || thresholds.decline_score > 100
        {
            return Err("POLICY_SCORE_THRESHOLDS_INVALID".into());
        }
        if thresholds.high_value_minor <= 0
            || thresholds.maximum_payment_minor < thresholds.high_value_minor
            || thresholds.maximum_loan_minor <= 0
        {
            return Err("POLICY_AMOUNT_THRESHOLDS_INVALID".into());
        }
        if thresholds.failed_attempt_review == 0
            || thresholds.failed_attempt_decline <= thresholds.failed_attempt_review
        {
            return Err("POLICY_ATTEMPT_THRESHOLDS_INVALID".into());
        }
        Ok(Self {
            version,
            thresholds,
        })
    }

    pub fn evaluate(&self, request: &AssessmentRequest) -> RiskEvaluation {
        let mut evidence = Vec::new();
        let mut score = 0u16;
        let mut hard_decline = false;
        let maximum = match request.subject_type.as_str() {
            "PAYMENT" => self.thresholds.maximum_payment_minor,
            "LOAN" => self.thresholds.maximum_loan_minor,
            _ => i64::MAX,
        };
        if request.amount_minor > maximum {
            score = 100;
            evidence.push(RuleEvidence {
                rule_code: "AMOUNT_ABOVE_POLICY_MAXIMUM".into(),
                outcome: RuleOutcome::Decline,
                points: 100,
                explanation: "Requested amount exceeds the configured subject limit".into(),
            });
            hard_decline = true;
        }
        if request.recent_failed_attempts >= self.thresholds.failed_attempt_decline {
            score = 100;
            evidence.push(RuleEvidence {
                rule_code: "REPEATED_FAILED_ATTEMPTS".into(),
                outcome: RuleOutcome::Decline,
                points: 100,
                explanation: "Recent failed attempts exceed the decline threshold".into(),
            });
            hard_decline = true;
        } else if request.recent_failed_attempts >= self.thresholds.failed_attempt_review {
            score = score.saturating_add(35);
            evidence.push(RuleEvidence {
                rule_code: "ELEVATED_FAILED_ATTEMPTS".into(),
                outcome: RuleOutcome::Review,
                points: 35,
                explanation: "Recent failed attempts require additional review".into(),
            });
        } else {
            evidence.push(passed("FAILED_ATTEMPT_CHECK", "Attempt count is within the sample threshold"));
        }
        if request.amount_minor >= self.thresholds.high_value_minor
            && request.account_age_days < self.thresholds.new_account_days
        {
            score = score.saturating_add(40);
            evidence.push(RuleEvidence {
                rule_code: "HIGH_VALUE_NEW_ACCOUNT".into(),
                outcome: RuleOutcome::Review,
                points: 40,
                explanation: "High-value activity on a recently opened account requires review".into(),
            });
        } else {
            evidence.push(passed("ACCOUNT_AGE_CHECK", "Account age and amount are within the sample threshold"));
        }
        if request.amount_minor >= self.thresholds.high_value_minor {
            score = score.saturating_add(15);
            evidence.push(RuleEvidence {
                rule_code: "HIGH_VALUE_ACTIVITY".into(),
                outcome: RuleOutcome::Review,
                points: 15,
                explanation: "Amount is above the standard monitoring threshold".into(),
            });
        }
        score = score.min(100);
        let band = risk_band(score);
        let (decision, reason_code, review_required) = if hard_decline || score >= self.thresholds.decline_score {
            ("DECLINE", "POLICY_DECLINE", true)
        } else if score >= self.thresholds.review_score {
            ("REVIEW", primary_reason(&evidence), true)
        } else {
            ("APPROVE", "WITHIN_SAMPLE_RULES", false)
        };
        RiskEvaluation {
            decision: decision.into(),
            reason_code: reason_code.into(),
            score,
            band,
            review_required,
            policy_version: self.version.clone(),
            evidence,
        }
    }
}

pub fn evaluate_with_default_policy(request: &AssessmentRequest) -> RiskEvaluation {
    RiskPolicy {
        version: "sample-2026-01".into(),
        thresholds: PolicyThresholds::default(),
    }
    .evaluate(request)
}

pub fn validate_policy_subjects(subject_types: &[String]) -> Result<(), String> {
    let supported = BTreeSet::from(["PAYMENT", "LOAN"]);
    for subject_type in subject_types {
        if !supported.contains(subject_type.as_str()) {
            return Err(format!("UNSUPPORTED_SUBJECT_TYPE:{subject_type}"));
        }
    }
    Ok(())
}

pub fn risk_band(score: u16) -> RiskBand {
    match score {
        0..=19 => RiskBand::Low,
        20..=39 => RiskBand::Guarded,
        40..=74 => RiskBand::Elevated,
        _ => RiskBand::Severe,
    }
}

fn passed(rule_code: &str, explanation: &str) -> RuleEvidence {
    RuleEvidence {
        rule_code: rule_code.into(),
        outcome: RuleOutcome::Pass,
        points: 0,
        explanation: explanation.into(),
    }
}

fn primary_reason(evidence: &[RuleEvidence]) -> &'static str {
    evidence
        .iter()
        .find(|item| item.outcome != RuleOutcome::Pass)
        .map(|item| match item.rule_code.as_str() {
            "HIGH_VALUE_NEW_ACCOUNT" => "HIGH_VALUE_NEW_ACCOUNT",
            "HIGH_VALUE_ACTIVITY" => "HIGH_VALUE_ACTIVITY",
            "ELEVATED_FAILED_ATTEMPTS" => "ELEVATED_FAILED_ATTEMPTS",
            "REPEATED_FAILED_ATTEMPTS" => "REPEATED_FAILED_ATTEMPTS",
            _ => "POLICY_REVIEW",
        })
        .unwrap_or("POLICY_REVIEW")
}

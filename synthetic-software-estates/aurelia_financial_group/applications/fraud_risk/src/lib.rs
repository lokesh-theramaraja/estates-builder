use serde::{Deserialize, Serialize};

#[derive(Debug, Deserialize)]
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
    if request.recent_failed_attempts >= 5 {
        return Ok(AssessmentDecision {
            decision: "DECLINE".into(),
            reason_code: "REPEATED_FAILED_ATTEMPTS".into(),
            review_required: true,
        });
    }
    if request.amount_minor > 2_000_000 && request.account_age_days < 30 {
        return Ok(AssessmentDecision {
            decision: "REVIEW".into(),
            reason_code: "HIGH_VALUE_NEW_ACCOUNT".into(),
            review_required: true,
        });
    }
    Ok(AssessmentDecision {
        decision: "APPROVE".into(),
        reason_code: "WITHIN_SAMPLE_RULES".into(),
        review_required: false,
    })
}

#[cfg(test)]
mod tests {
    use super::*;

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
        let result = assess(&request(250_000, 5, 0)).unwrap();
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
}

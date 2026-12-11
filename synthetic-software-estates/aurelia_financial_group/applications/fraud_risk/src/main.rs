use axum::{
    extract::State,
    http::StatusCode,
    routing::{get, post},
    Json, Router,
};
use aurelia_fraud_risk::policy::{RiskBand, RuleEvidence};
use aurelia_fraud_risk::risk_service::RiskDecisionService;
use aurelia_fraud_risk::AssessmentRequest;
use serde::Serialize;
use std::net::SocketAddr;
use std::sync::Arc;
use std::time::SystemTime;

#[derive(Serialize)]
struct ErrorResponse {
    error: String,
}

#[derive(Serialize)]
#[serde(rename_all = "camelCase")]
struct RiskAssessmentResponse {
    assessment_id: String,
    decision: String,
    reason_code: String,
    review_required: bool,
    review_case_id: Option<String>,
    score: u16,
    risk_band: RiskBand,
    policy_version: String,
    evidence: Vec<RuleEvidence>,
}

async fn health() -> &'static str {
    "ok"
}

async fn assess_request(
    State(service): State<Arc<RiskDecisionService>>,
    Json(request): Json<AssessmentRequest>,
) -> Result<Json<RiskAssessmentResponse>, (StatusCode, Json<ErrorResponse>)> {
    let decision = service
        .evaluate(&request, SystemTime::now())
        .map_err(|error| {
            let status = if error.contains("INVALID")
                || error.contains("REQUIRED")
                || error.contains("POSITIVE")
            {
                StatusCode::UNPROCESSABLE_ENTITY
            } else {
                StatusCode::SERVICE_UNAVAILABLE
            };
            (status, Json(ErrorResponse { error }))
        })?;
    let evaluation = decision.evaluation;
    Ok(Json(RiskAssessmentResponse {
        assessment_id: decision.assessment_id,
        decision: evaluation.decision,
        reason_code: evaluation.reason_code,
        review_required: evaluation.review_required,
        review_case_id: decision.review_case_id,
        score: evaluation.score,
        risk_band: evaluation.band,
        policy_version: evaluation.policy_version,
        evidence: evaluation.evidence,
    }))
}

#[tokio::main]
async fn main() -> Result<(), Box<dyn std::error::Error>> {
    let state = Arc::new(RiskDecisionService::sample()?);
    let app = Router::new()
        .route("/health", get(health))
        .route("/internal/v1/risk-assessments", post(assess_request))
        .with_state(state);
    let address: SocketAddr = std::env::var("LISTEN_ADDR")
        .unwrap_or_else(|_| "0.0.0.0:8085".into())
        .parse()?;
    let listener = tokio::net::TcpListener::bind(address).await?;
    axum::serve(listener, app).await?;
    Ok(())
}

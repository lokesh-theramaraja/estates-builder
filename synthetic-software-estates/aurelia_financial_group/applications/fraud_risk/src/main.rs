use axum::{
    extract::State,
    http::StatusCode,
    routing::{get, post},
    Json, Router,
};
use aurelia_fraud_risk::{assess, AssessmentDecision, AssessmentRequest};
use serde::Serialize;

#[derive(Serialize)]
struct ErrorResponse {
    error: &'static str,
}

async fn health() -> &'static str {
    "ok"
}

async fn assess_request(
    State(_state): State<()>,
    Json(request): Json<AssessmentRequest>,
) -> Result<Json<AssessmentDecision>, (StatusCode, Json<ErrorResponse>)> {
    assess(&request).map(Json).map_err(|error| {
        (
            StatusCode::UNPROCESSABLE_ENTITY,
            Json(ErrorResponse { error }),
        )
    })
}

#[tokio::main]
async fn main() {
    let app = Router::new()
        .route("/health", get(health))
        .route("/internal/v1/risk-assessments", post(assess_request))
        .with_state(());
    let listener = tokio::net::TcpListener::bind("0.0.0.0:8085")
        .await
        .expect("bind risk service listener");
    axum::serve(listener, app).await.expect("serve risk API");
}

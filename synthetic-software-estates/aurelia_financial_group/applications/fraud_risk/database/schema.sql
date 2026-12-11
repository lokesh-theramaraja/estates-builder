CREATE TABLE risk_assessment (
    risk_assessment_id UUID PRIMARY KEY,
    subject_type VARCHAR(16) NOT NULL CHECK (subject_type IN ('PAYMENT','LOAN')),
    subject_id UUID NOT NULL,
    decision VARCHAR(12) NOT NULL CHECK (decision IN ('APPROVE','REVIEW','DECLINE')),
    reason_code VARCHAR(48) NOT NULL,
    model_version VARCHAR(24) NOT NULL,
    correlation_id VARCHAR(80) NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);
CREATE INDEX risk_subject_time ON risk_assessment(subject_type, subject_id, created_at DESC);

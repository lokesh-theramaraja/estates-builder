CREATE TABLE loan_application (
    loan_application_id UUID PRIMARY KEY,
    customer_id UUID NOT NULL,
    requested_amount_minor BIGINT NOT NULL CHECK (requested_amount_minor BETWEEN 100000 AND 50000000),
    currency CHAR(3) NOT NULL CHECK (currency IN ('USD','EUR','GBP')),
    term_months SMALLINT NOT NULL CHECK (term_months BETWEEN 6 AND 360),
    status VARCHAR(20) NOT NULL CHECK (status IN ('SUBMITTED','UNDER_REVIEW','APPROVED','DECLINED')),
    correlation_id VARCHAR(80) NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);
CREATE INDEX loan_customer_created ON loan_application(customer_id, created_at DESC);

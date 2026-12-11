CREATE TABLE payment (
    payment_id UUID PRIMARY KEY,
    customer_id UUID NOT NULL,
    source_account_id UUID NOT NULL,
    destination_account_id UUID NOT NULL,
    amount_minor BIGINT NOT NULL CHECK (amount_minor BETWEEN 1 AND 10000000),
    currency CHAR(3) NOT NULL CHECK (currency IN ('USD','EUR','GBP')),
    status VARCHAR(16) NOT NULL CHECK (status IN ('RECEIVED','RISK_REVIEW','POSTED','REJECTED')),
    idempotency_key VARCHAR(80) NOT NULL UNIQUE CHECK (idempotency_key ~ '^[A-Za-z0-9._:-]{8,80}$'),
    correlation_id VARCHAR(80) NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);
CREATE INDEX payment_customer_created ON payment(customer_id, created_at DESC);

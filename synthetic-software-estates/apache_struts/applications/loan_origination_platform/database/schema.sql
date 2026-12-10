CREATE TABLE loan_applications (
    id UUID PRIMARY KEY,
    customer_id UUID NOT NULL,
    requested_amount NUMERIC(18,2) NOT NULL,
    term_months INTEGER NOT NULL,
    status VARCHAR(20) NOT NULL,
    decision_reason VARCHAR(500),
    created_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    updated_at TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT loan_amount_range CHECK (requested_amount >= 1000 AND requested_amount <= 500000),
    CONSTRAINT loan_term_range CHECK (term_months >= 6 AND term_months <= 360)
);

CREATE INDEX idx_loans_customer ON loan_applications(customer_id);
CREATE INDEX idx_loans_status ON loan_applications(status);

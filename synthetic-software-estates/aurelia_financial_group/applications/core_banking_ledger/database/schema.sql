CREATE TABLE customer (
    customer_id UUID PRIMARY KEY,
    legal_name VARCHAR(160) NOT NULL,
    status VARCHAR(16) NOT NULL CHECK (status IN ('PENDING','ACTIVE','SUSPENDED','CLOSED'))
);

CREATE TABLE deposit_account (
    account_id UUID PRIMARY KEY,
    customer_id UUID NOT NULL REFERENCES customer(customer_id),
    currency CHAR(3) NOT NULL,
    status VARCHAR(16) NOT NULL CHECK (status IN ('OPEN','FROZEN','CLOSED')),
    available_balance_minor BIGINT NOT NULL CHECK (available_balance_minor >= 0)
);

CREATE TABLE ledger_transaction (
    transaction_id UUID PRIMARY KEY,
    idempotency_key VARCHAR(80) NOT NULL UNIQUE CHECK (idempotency_key ~ '^[A-Za-z0-9._:-]{8,80}$'),
    currency CHAR(3) NOT NULL,
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE ledger_entry (
    entry_id UUID PRIMARY KEY,
    transaction_id UUID NOT NULL REFERENCES ledger_transaction(transaction_id),
    account_id UUID NOT NULL REFERENCES deposit_account(account_id),
    signed_amount_minor BIGINT NOT NULL CHECK (signed_amount_minor <> 0),
    created_at TIMESTAMPTZ NOT NULL DEFAULT CURRENT_TIMESTAMP
);
CREATE INDEX ledger_entry_account_time ON ledger_entry(account_id, created_at);

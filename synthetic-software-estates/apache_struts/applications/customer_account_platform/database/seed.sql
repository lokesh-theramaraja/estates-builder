INSERT INTO customers (id, full_name, email, status) VALUES
('11111111-1111-1111-1111-111111111111', 'Aisha Rahman', 'aisha.rahman@example.test', 'ACTIVE'),
('22222222-2222-2222-2222-222222222222', 'Mateo Silva', 'mateo.silva@example.test', 'ACTIVE');

INSERT INTO accounts (id, customer_id, account_number, account_type, status, balance) VALUES
('aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa', '11111111-1111-1111-1111-111111111111', 'MFG1000001', 'CHECKING', 'ACTIVE', 1250.00),
('bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb', '22222222-2222-2222-2222-222222222222', 'MFG1000002', 'SAVINGS', 'ACTIVE', 5000.00);

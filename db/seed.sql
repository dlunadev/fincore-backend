-- FinCore seed data
-- Run AFTER migrations: dotnet ef database update

-- Accounts (5: 4 active, 1 inactive)
INSERT INTO accounts (id, account_number, holder_name, currency, balance, status, created_at, updated_at) VALUES
  ('a1000000-0000-0000-0000-000000000001', 'ACC-001', 'Empresa Logística SA',   'USD', 150000.0000, 'Active',   NOW(), NOW()),
  ('a1000000-0000-0000-0000-000000000002', 'ACC-002', 'Comercial Andina Ltda',  'USD',  85000.0000, 'Active',   NOW(), NOW()),
  ('a1000000-0000-0000-0000-000000000003', 'ACC-003', 'Inversiones Norte SpA',  'USD', 220000.0000, 'Active',   NOW(), NOW()),
  ('a1000000-0000-0000-0000-000000000004', 'ACC-004', 'Distribuidora Sur Eirl', 'USD',  40000.0000, 'Active',   NOW(), NOW()),
  ('a1000000-0000-0000-0000-000000000005', 'ACC-005', 'Constructora Delta SA',  'USD',   5000.0000, 'Inactive', NOW(), NOW());

-- Transactions (10: 2 Completed, 1 Rejected, 7 Pending)
INSERT INTO transactions (id, source_account_id, destination_account_id, type, amount, status, created_at, updated_at) VALUES
  ('b1000000-0000-0000-0000-000000000001', 'a1000000-0000-0000-0000-000000000001', 'a1000000-0000-0000-0000-000000000002', 'Debit',  12000.0000, 'Completed', NOW() - INTERVAL '5 days', NOW()),
  ('b1000000-0000-0000-0000-000000000002', 'a1000000-0000-0000-0000-000000000002', 'a1000000-0000-0000-0000-000000000003', 'Credit',  8500.0000, 'Pending',   NOW() - INTERVAL '4 days', NOW()),
  ('b1000000-0000-0000-0000-000000000003', 'a1000000-0000-0000-0000-000000000003', 'a1000000-0000-0000-0000-000000000001', 'Debit',  30000.0000, 'Completed', NOW() - INTERVAL '3 days', NOW()),
  ('b1000000-0000-0000-0000-000000000004', 'a1000000-0000-0000-0000-000000000001', 'a1000000-0000-0000-0000-000000000004', 'Credit',  5200.0000, 'Pending',   NOW() - INTERVAL '3 days', NOW()),
  ('b1000000-0000-0000-0000-000000000005', 'a1000000-0000-0000-0000-000000000004', 'a1000000-0000-0000-0000-000000000002', 'Debit',   3000.0000, 'Rejected',  NOW() - INTERVAL '2 days', NOW()),
  ('b1000000-0000-0000-0000-000000000006', 'a1000000-0000-0000-0000-000000000002', 'a1000000-0000-0000-0000-000000000004', 'Credit', 15000.0000, 'Pending',   NOW() - INTERVAL '2 days', NOW()),
  ('b1000000-0000-0000-0000-000000000007', 'a1000000-0000-0000-0000-000000000003', 'a1000000-0000-0000-0000-000000000004', 'Debit',   7500.0000, 'Pending',   NOW() - INTERVAL '1 day',  NOW()),
  ('b1000000-0000-0000-0000-000000000008', 'a1000000-0000-0000-0000-000000000001', 'a1000000-0000-0000-0000-000000000003', 'Credit', 20000.0000, 'Pending',   NOW() - INTERVAL '1 day',  NOW()),
  ('b1000000-0000-0000-0000-000000000009', 'a1000000-0000-0000-0000-000000000004', 'a1000000-0000-0000-0000-000000000003', 'Debit',   1800.0000, 'Pending',   NOW() - INTERVAL '12 hours', NOW()),
  ('b1000000-0000-0000-0000-000000000010', 'a1000000-0000-0000-0000-000000000002', 'a1000000-0000-0000-0000-000000000001', 'Credit',  9000.0000, 'Pending',   NOW(),                       NOW());

-- Audit logs for the 2 Completed and 1 Rejected transactions
INSERT INTO audit_logs (id, transaction_id, performed_by, previous_status, new_status, timestamp) VALUES
  ('c1000000-0000-0000-0000-000000000001', 'b1000000-0000-0000-0000-000000000001', 'system-seed', 'Pending', 'Completed', NOW() - INTERVAL '5 days'),
  ('c1000000-0000-0000-0000-000000000002', 'b1000000-0000-0000-0000-000000000003', 'system-seed', 'Pending', 'Completed', NOW() - INTERVAL '3 days'),
  ('c1000000-0000-0000-0000-000000000003', 'b1000000-0000-0000-0000-000000000005', 'system-seed', 'Pending', 'Rejected',  NOW() - INTERVAL '2 days');

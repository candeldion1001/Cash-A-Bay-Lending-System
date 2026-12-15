-- Run this script in SQLyog to create the Cash-A-Bay database.
-- It creates the normalized core tables and starter loan products.
CREATE DATABASE IF NOT EXISTS cashabay_lending CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE cashabay_lending;

CREATE TABLE IF NOT EXISTS user_accounts (
  id VARCHAR(64) NOT NULL PRIMARY KEY,
  username VARCHAR(50) NOT NULL UNIQUE,
  display_name VARCHAR(100) NOT NULL,
  ROLE VARCHAR(30) NOT NULL,
  is_active TINYINT(1) NOT NULL DEFAULT 1,
  password_salt VARCHAR(128) NOT NULL,
  password_hash VARCHAR(128) NOT NULL,
  created_at DATETIME NOT NULL,
  INDEX ix_users_role_active (ROLE,is_active)
) ENGINE=INNODB;

CREATE TABLE IF NOT EXISTS borrowers (
  id VARCHAR(64) NOT NULL PRIMARY KEY,
  account_id VARCHAR(64) NULL UNIQUE,
  full_name VARCHAR(100) NOT NULL,
  phone TEXT NULL,
  email TEXT NULL,
  address TEXT NULL,
  identification_type VARCHAR(50) NULL,
  identification_number TEXT NULL,
  created_at DATETIME NOT NULL,
  archived_at DATETIME NULL,
  INDEX ix_borrowers_name (full_name),
  CONSTRAINT fk_borrowers_account FOREIGN KEY (account_id) REFERENCES user_accounts(id) ON DELETE SET NULL ON UPDATE CASCADE
) ENGINE=INNODB;

CREATE TABLE IF NOT EXISTS loan_products (
  calculation_method VARCHAR(20) NOT NULL DEFAULT 'Diminishing',
  id VARCHAR(64) NOT NULL PRIMARY KEY,
  name VARCHAR(80) NOT NULL UNIQUE,
  interest_type VARCHAR(20) NOT NULL,
  annual_interest_rate DECIMAL(7,4) NOT NULL,
  processing_fee DECIMAL(7,4) NOT NULL,
  minimum_amount DECIMAL(14,2) NOT NULL,
  maximum_amount DECIMAL(14,2) NOT NULL,
  collateral_required TINYINT(1) NOT NULL DEFAULT 0,
  grace_period_days INT NOT NULL DEFAULT 0,
  late_penalty_rate DECIMAL(7,4) NOT NULL DEFAULT 0,
  is_active TINYINT(1) NOT NULL DEFAULT 1
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS loan_product_terms (
  product_id VARCHAR(64) NOT NULL,
  term_months INT NOT NULL,
  PRIMARY KEY (product_id,term_months),
  CONSTRAINT fk_product_terms_product FOREIGN KEY (product_id) REFERENCES loan_products(id) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS loan_product_documents (
  product_id VARCHAR(64) NOT NULL,
  document_name VARCHAR(120) NOT NULL,
  PRIMARY KEY (product_id,document_name),
  CONSTRAINT fk_product_documents_product FOREIGN KEY (product_id) REFERENCES loan_products(id) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS loan_applications (
  profile_id VARCHAR(64) NOT NULL,
  officer_id VARCHAR(64) NULL,
  id VARCHAR(64) NOT NULL PRIMARY KEY,
  reference VARCHAR(64) NOT NULL UNIQUE,
  name_at_submission VARCHAR(100) NOT NULL,
  loan_product_id VARCHAR(64) NOT NULL,
  requested_amount DECIMAL(14,2) NOT NULL,
  purpose VARCHAR(500) NOT NULL,
  term_months INT NOT NULL,
  desired_release_date DATE NOT NULL,
  co_maker VARCHAR(150) NULL,
  collateral_notes VARCHAR(500) NULL,
  status VARCHAR(30) NOT NULL DEFAULT 'Pending',
  submitted_at DATETIME NOT NULL,
  review_notes VARCHAR(1000) NULL,
  INDEX ix_applications_status_date (status,submitted_at),
  CONSTRAINT fk_application_profile FOREIGN KEY (profile_id) REFERENCES borrowers(id) ON DELETE RESTRICT,
  CONSTRAINT fk_application_officer FOREIGN KEY (officer_id) REFERENCES user_accounts(id) ON DELETE SET NULL,
  CONSTRAINT fk_application_product FOREIGN KEY (loan_product_id) REFERENCES loan_products(id) ON DELETE RESTRICT
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS loan_application_documents (
  application_id VARCHAR(64) NOT NULL,
  document_name VARCHAR(120) NOT NULL,
  PRIMARY KEY (application_id,document_name),
  CONSTRAINT fk_application_documents_application FOREIGN KEY (application_id)
    REFERENCES loan_applications(id) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS loan_application_document_reviews (
  application_id VARCHAR(64) NOT NULL,
  document_name VARCHAR(120) NOT NULL,
  verification_status VARCHAR(30) NOT NULL DEFAULT 'Pending',
  verification_notes VARCHAR(500) NULL,
  verified_at DATETIME NULL,
  PRIMARY KEY (application_id,document_name),
  CONSTRAINT fk_application_document_review FOREIGN KEY (application_id,document_name)
    REFERENCES loan_application_documents(application_id,document_name) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS loan_application_status_history (
  id BIGINT NOT NULL AUTO_INCREMENT PRIMARY KEY,
  application_id VARCHAR(64) NOT NULL,
  previous_status VARCHAR(30) NULL,
  new_status VARCHAR(30) NOT NULL,
  changed_at DATETIME NOT NULL,
  notes VARCHAR(1000) NULL,
  INDEX ix_application_history (application_id,changed_at),
  CONSTRAINT fk_application_status_history FOREIGN KEY (application_id)
    REFERENCES loan_applications(id) ON DELETE CASCADE ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS loan_disbursements (
  calculation_method VARCHAR(20) NOT NULL DEFAULT 'Diminishing',
  daily_penalty_rate DECIMAL(7,4) NULL,
  grace_days INT NOT NULL DEFAULT 0,
  id VARCHAR(64) NOT NULL PRIMARY KEY,
  reference VARCHAR(64) NOT NULL UNIQUE,
  application_id VARCHAR(64) NOT NULL UNIQUE,
  borrower_name VARCHAR(100) NOT NULL,
  loan_product VARCHAR(80) NOT NULL,
  interest_type VARCHAR(20) NOT NULL,
  principal DECIMAL(14,2) NOT NULL,
  annual_interest_rate DECIMAL(7,4) NOT NULL,
  service_charge DECIMAL(14,2) NOT NULL,
  monthly_installment DECIMAL(14,2) NOT NULL,
  total_payable DECIMAL(14,2) NOT NULL,
  term_months INT NOT NULL,
  disbursed_at DATETIME NOT NULL,
  recorded_by VARCHAR(100) NOT NULL,
  INDEX ix_disbursements_date (disbursed_at),
  CONSTRAINT fk_disbursements_application FOREIGN KEY (application_id)
    REFERENCES loan_applications(id) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS loan_payments (
  id VARCHAR(64) NOT NULL PRIMARY KEY,
  reference VARCHAR(64) NOT NULL UNIQUE,
  loan_application_id VARCHAR(64) NOT NULL,
  amount DECIMAL(14,2) NOT NULL,
  payment_type VARCHAR(30) NOT NULL,
  payment_method VARCHAR(30) NOT NULL,
  paid_at DATETIME NOT NULL,
  recorded_by VARCHAR(100) NOT NULL,
  INDEX ix_loan_payments_application_date (loan_application_id,paid_at),
  CONSTRAINT fk_loan_payments_application FOREIGN KEY (loan_application_id)
    REFERENCES loan_applications(id) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS loan_payment_schedule (
  carried_penalty DECIMAL(14,2) NOT NULL DEFAULT 0,
  id VARCHAR(64) NOT NULL PRIMARY KEY,
  loan_application_id VARCHAR(64) NOT NULL,
  installment_no INT NOT NULL,
  due_date DATE NOT NULL,
  principal_due DECIMAL(14,2) NOT NULL,
  interest_due DECIMAL(14,2) NOT NULL,
  penalty_due DECIMAL(14,2) NOT NULL DEFAULT 0,
  charges_due DECIMAL(14,2) NOT NULL DEFAULT 0,
  UNIQUE KEY uq_schedule_installment (loan_application_id,installment_no),
  INDEX ix_schedule_due (due_date),
  CONSTRAINT fk_schedule_application FOREIGN KEY (loan_application_id)
    REFERENCES loan_applications(id) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS loan_payment_allocations (
  payment_id VARCHAR(64) NOT NULL,
  installment_id VARCHAR(64) NOT NULL,
  interest_amount DECIMAL(14,2) NOT NULL DEFAULT 0,
  principal_amount DECIMAL(14,2) NOT NULL DEFAULT 0,
  penalty_amount DECIMAL(14,2) NOT NULL DEFAULT 0,
  charges_amount DECIMAL(14,2) NOT NULL DEFAULT 0,
  PRIMARY KEY (payment_id,installment_id),
  CONSTRAINT fk_allocation_payment FOREIGN KEY (payment_id)
    REFERENCES loan_payments(id) ON DELETE RESTRICT ON UPDATE CASCADE,
  CONSTRAINT fk_allocation_schedule FOREIGN KEY (installment_id)
    REFERENCES loan_payment_schedule(id) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS loan_receipt_sequences (
  receipt_year INT NOT NULL PRIMARY KEY,
  last_number BIGINT NOT NULL DEFAULT 0
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS app_migrations (
  migration_key VARCHAR(100) NOT NULL PRIMARY KEY,
  completed_at DATETIME NOT NULL
) ENGINE=InnoDB;

-- Starter products are idempotent; a clean first app launch may customize them.
INSERT INTO loan_products(id,name,interest_type,annual_interest_rate,processing_fee,minimum_amount,maximum_amount,collateral_required,grace_period_days,late_penalty_rate,is_active)
VALUES
('seed-personal','Personal Loan','Fixed',12,2,5000,100000,0,3,2,1),
('seed-emergency','Emergency Loan','Fixed',10,1,2000,30000,0,2,2,1),
('seed-salary','Salary Loan','Fixed',9,1,10000,250000,0,3,2,1)
ON DUPLICATE KEY UPDATE name=VALUES(name);

INSERT IGNORE INTO loan_product_terms(product_id,term_months) VALUES
('seed-personal',6),('seed-personal',12),('seed-personal',18),('seed-personal',24),
('seed-emergency',6),('seed-emergency',12),
('seed-salary',6),('seed-salary',12),('seed-salary',18),('seed-salary',24);

INSERT IGNORE INTO loan_product_documents(product_id,document_name) VALUES
('seed-personal','Government ID'),('seed-personal','Proof of income'),('seed-personal','Proof of address'),
('seed-emergency','Government ID'),('seed-emergency','Proof of income'),
('seed-salary','Government ID'),('seed-salary','Certificate of employment'),('seed-salary','Recent payslips');

-- No sample user is inserted. Launch the app and create the first Admin account.

CREATE TABLE IF NOT EXISTS borrower_blacklist (
    borrower_id VARCHAR(64) PRIMARY KEY,
    listed_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    reason VARCHAR(500) NOT NULL,
    FOREIGN KEY (borrower_id) REFERENCES borrowers(id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS borrower_details (
  borrower_id VARCHAR(64) PRIMARY KEY,
  employer VARCHAR(150) NOT NULL,
  monthly_income DECIMAL(14,2) NOT NULL,
  employed_since DATE NULL,
  vip TINYINT(1) NOT NULL DEFAULT 0,
  FOREIGN KEY (borrower_id) REFERENCES borrowers(id)
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS lending_settings (
  id INT PRIMARY KEY,
  officer_limit DECIMAL(14,2) NOT NULL
) ENGINE=InnoDB;
INSERT IGNORE INTO lending_settings(id,officer_limit) VALUES(1,50000);

CREATE TABLE IF NOT EXISTS staff_audit (
  id BIGINT AUTO_INCREMENT PRIMARY KEY,
  actor_id VARCHAR(64) NOT NULL,
  actor_name VARCHAR(100) NOT NULL,
  event_type VARCHAR(64) NOT NULL,
  subject_id VARCHAR(64) NOT NULL,
  details VARCHAR(1500) NOT NULL,
  created_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS borrower_guarantors (
  borrower_id VARCHAR(64) NOT NULL,
  position_no INT NOT NULL,
  full_name VARCHAR(100) NOT NULL,
  contact VARCHAR(80) NOT NULL,
  PRIMARY KEY (borrower_id,position_no),
  CONSTRAINT fk_guarantor_profile FOREIGN KEY (borrower_id) REFERENCES borrowers(id) ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE OR REPLACE SQL SECURITY INVOKER VIEW loan_application_details AS
SELECT a.id,a.reference,a.profile_id,a.officer_id,b.account_id AS borrower_account_id,
       a.name_at_submission AS borrower_name,a.loan_product_id,p.name AS loan_product,
       a.requested_amount,a.purpose,a.term_months,a.desired_release_date,a.co_maker,
       a.collateral_notes,a.status,a.submitted_at,a.review_notes
FROM loan_applications a
JOIN borrowers b ON b.id=a.profile_id
JOIN loan_products p ON p.id=a.loan_product_id;

CREATE OR REPLACE SQL SECURITY INVOKER VIEW installment_payments AS
SELECT installment_id,SUM(principal_amount) AS principal_paid,SUM(interest_amount) AS interest_paid,
       SUM(penalty_amount) AS penalty_paid,SUM(charges_amount) AS charges_paid
FROM loan_payment_allocations
GROUP BY installment_id;

CREATE OR REPLACE SQL SECURITY INVOKER VIEW loan_installment_balances AS
SELECT s.id,s.loan_application_id,s.installment_no,s.due_date,s.principal_due,s.interest_due,
       s.penalty_due,s.charges_due,s.carried_penalty,
       COALESCE(x.principal_paid,0) AS principal_paid,COALESCE(x.interest_paid,0) AS interest_paid,
       COALESCE(x.penalty_paid,0) AS penalty_paid,COALESCE(x.charges_paid,0) AS charges_paid,
       CASE
         WHEN s.principal_due+s.interest_due+s.penalty_due+s.charges_due <=
              COALESCE(x.principal_paid+x.interest_paid+x.penalty_paid+x.charges_paid,0) THEN 'Paid'
         WHEN DATEDIFF(CURDATE(),s.due_date) > IF(d.daily_penalty_rate IS NULL,p.grace_period_days,d.grace_days) THEN 'Overdue'
         WHEN x.principal_paid+x.interest_paid+x.penalty_paid+x.charges_paid > 0 THEN 'Partially Paid'
         WHEN CURDATE()>=s.due_date THEN 'Due'
         ELSE 'Upcoming'
       END AS status
FROM loan_payment_schedule s
JOIN loan_applications a ON a.id=s.loan_application_id
JOIN loan_products p ON p.id=a.loan_product_id
LEFT JOIN loan_disbursements d ON d.application_id=s.loan_application_id
LEFT JOIN installment_payments x ON x.installment_id=s.id;

INSERT IGNORE INTO app_migrations(migration_key,completed_at)
SELECT '007_database_normalization',NOW() FROM information_schema.columns
WHERE table_schema=DATABASE() AND table_name='loan_applications' AND column_name='loan_product_id';

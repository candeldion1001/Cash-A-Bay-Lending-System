USE cashabay_lending;
SET @ddl = IF(EXISTS(SELECT 1 FROM information_schema.columns WHERE table_schema=DATABASE()
    AND table_name='loan_products' AND column_name='calculation_method'), 'SELECT 1', 'ALTER TABLE loan_products ADD COLUMN calculation_method VARCHAR(20) NOT NULL DEFAULT ''Diminishing''');
PREPARE change_schema FROM @ddl;
EXECUTE change_schema;
DEALLOCATE PREPARE change_schema;
SET @ddl = IF(EXISTS(SELECT 1 FROM information_schema.columns WHERE table_schema=DATABASE()
    AND table_name='loan_disbursements' AND column_name='calculation_method'), 'SELECT 1', 'ALTER TABLE loan_disbursements ADD COLUMN calculation_method VARCHAR(20) NOT NULL DEFAULT ''Diminishing''');
PREPARE change_schema FROM @ddl;
EXECUTE change_schema;
DEALLOCATE PREPARE change_schema;
SET @ddl = IF(EXISTS(SELECT 1 FROM information_schema.columns WHERE table_schema=DATABASE()
    AND table_name='loan_disbursements' AND column_name='daily_penalty_rate'), 'SELECT 1', 'ALTER TABLE loan_disbursements ADD COLUMN daily_penalty_rate DECIMAL(7,4) NULL');
PREPARE change_schema FROM @ddl;
EXECUTE change_schema;
DEALLOCATE PREPARE change_schema;
SET @ddl = IF(EXISTS(SELECT 1 FROM information_schema.columns WHERE table_schema=DATABASE()
    AND table_name='loan_disbursements' AND column_name='grace_days'), 'SELECT 1', 'ALTER TABLE loan_disbursements ADD COLUMN grace_days INT NOT NULL DEFAULT 0');
PREPARE change_schema FROM @ddl;
EXECUTE change_schema;
DEALLOCATE PREPARE change_schema;
SET @ddl = IF(EXISTS(SELECT 1 FROM information_schema.columns WHERE table_schema=DATABASE()
    AND table_name='loan_applications' AND column_name='profile_id'), 'SELECT 1', 'ALTER TABLE loan_applications ADD COLUMN profile_id VARCHAR(64) NULL');
PREPARE change_schema FROM @ddl;
EXECUTE change_schema;
DEALLOCATE PREPARE change_schema;
SET @ddl = IF(EXISTS(SELECT 1 FROM information_schema.columns WHERE table_schema=DATABASE()
    AND table_name='loan_applications' AND column_name='officer_id'), 'SELECT 1', 'ALTER TABLE loan_applications ADD COLUMN officer_id VARCHAR(64) NULL');
PREPARE change_schema FROM @ddl;
EXECUTE change_schema;
DEALLOCATE PREPARE change_schema;
SET @ddl = IF(EXISTS(SELECT 1 FROM information_schema.columns WHERE table_schema=DATABASE()
    AND table_name='loan_payment_schedule' AND column_name='carried_penalty'), 'SELECT 1', 'ALTER TABLE loan_payment_schedule ADD COLUMN carried_penalty DECIMAL(14,2) NOT NULL DEFAULT 0');
PREPARE change_schema FROM @ddl;
EXECUTE change_schema;
DEALLOCATE PREPARE change_schema;

CREATE TABLE IF NOT EXISTS borrower_details (
  borrower_id VARCHAR(64) PRIMARY KEY,
  employer VARCHAR(150) NOT NULL,
  monthly_income DECIMAL(14,2) NOT NULL,
  employed_since DATE NULL,
  vip TINYINT(1) NOT NULL DEFAULT 0,
  guarantor_name VARCHAR(100) NOT NULL,
  guarantor_contact VARCHAR(80) NOT NULL,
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

UPDATE loan_applications a JOIN borrowers b ON b.account_id=a.borrower_account_id
SET a.profile_id=b.id WHERE a.profile_id IS NULL;

SET @ddl = IF(EXISTS(SELECT 1 FROM information_schema.table_constraints WHERE constraint_schema=DATABASE()
    AND table_name='loan_applications' AND constraint_name='fk_application_profile'), 'SELECT 1',
    'ALTER TABLE loan_applications ADD CONSTRAINT fk_application_profile FOREIGN KEY (profile_id) REFERENCES borrowers(id) ON DELETE SET NULL');
PREPARE change_schema FROM @ddl;
EXECUTE change_schema;
DEALLOCATE PREPARE change_schema;

SET @ddl = IF(EXISTS(SELECT 1 FROM information_schema.table_constraints WHERE constraint_schema=DATABASE()
    AND table_name='loan_applications' AND constraint_name='fk_application_officer'), 'SELECT 1',
    'ALTER TABLE loan_applications ADD CONSTRAINT fk_application_officer FOREIGN KEY (officer_id) REFERENCES user_accounts(id) ON DELETE SET NULL');
PREPARE change_schema FROM @ddl;
EXECUTE change_schema;
DEALLOCATE PREPARE change_schema;

ALTER TABLE borrowers MODIFY phone TEXT NULL, MODIFY email TEXT NULL,
    MODIFY address TEXT NULL, MODIFY identification_number TEXT NULL;

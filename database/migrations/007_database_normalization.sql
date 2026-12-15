-- Select the intended database first. Requires 006. Back up and close all clients.
-- Run the entire file in SQLyog. DDL commits implicitly. Restore on a DDL failure.
DELIMITER $$
DROP PROCEDURE IF EXISTS cashabay_migrate_007$$
CREATE PROCEDURE cashabay_migrate_007()
migration: BEGIN
  IF EXISTS (SELECT 1 FROM app_migrations WHERE migration_key='007_database_normalization') THEN
    LEAVE migration;
  END IF;
  IF NOT EXISTS (SELECT 1 FROM information_schema.columns
    WHERE table_schema=DATABASE() AND table_name='loan_payment_schedule' AND column_name='carried_penalty')
    OR EXISTS (SELECT 1 FROM information_schema.columns
    WHERE table_schema=DATABASE() AND table_name='loan_applications' AND column_name='loan_product_id') THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT='Expected migration 006. Check database and migration state.';
  END IF;

  -- Never match a person by name or silently change who can see an existing loan.
  IF EXISTS (SELECT 1 FROM loan_applications a
      LEFT JOIN borrowers b ON b.id=a.profile_id
      LEFT JOIN borrowers linked ON linked.account_id=a.borrower_account_id
      WHERE (a.profile_id IS NULL AND linked.id IS NULL) OR
        (a.profile_id IS NOT NULL AND (b.id IS NULL OR NOT (b.account_id <=> a.borrower_account_id)))) THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT='Resolve missing or conflicting borrower links before migration.';
  END IF;
  IF EXISTS (SELECT 1 FROM loan_applications a LEFT JOIN loan_products p ON p.name=a.loan_product
      WHERE p.id IS NULL) THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT='Unmatched loan product. Resolve the product name first.';
  END IF;
  IF EXISTS (SELECT 1 FROM loan_payments p LEFT JOIN loan_payment_allocations x ON x.payment_id=p.id
      GROUP BY p.id HAVING COUNT(DISTINCT BINARY x.payment_type)<>1 OR MIN(TRIM(x.payment_type))='') THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT='Missing or conflicting payment type. Reconcile allocations first.';
  END IF;
  IF EXISTS (SELECT 1 FROM loan_payment_allocations x JOIN loan_payments p ON p.id=x.payment_id
      JOIN loan_payment_schedule s ON s.id=x.installment_id
      WHERE p.loan_application_id<>s.loan_application_id) THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT='Payment allocation linked to another loan.';
  END IF;

  IF EXISTS (SELECT 1 FROM borrowers WHERE is_archived<>(archived_at IS NOT NULL)) THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT='Reconcile archive flags and dates before migration.';
  END IF;
  IF EXISTS (SELECT 1 FROM loan_disbursements d JOIN loan_applications a ON a.id=d.application_id
      WHERE BINARY a.reference<>BINARY d.application_reference) THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT='Reconcile disbursement references before migration.';
  END IF;
  IF EXISTS (SELECT 1 FROM loan_payments p JOIN loan_payment_allocations x ON x.payment_id=p.id
      GROUP BY p.id,p.amount HAVING p.amount<>SUM(x.principal_amount+x.interest_amount+x.penalty_amount+x.charges_amount)) THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT='Receipt totals do not match allocations.';
  END IF;
  IF EXISTS (SELECT 1 FROM loan_payment_schedule s LEFT JOIN
      (SELECT installment_id,SUM(principal_amount) AS principal_paid,SUM(interest_amount) AS interest_paid,
       SUM(penalty_amount) AS penalty_paid,SUM(charges_amount) AS charges_paid
       FROM loan_payment_allocations GROUP BY installment_id) x ON x.installment_id=s.id
      WHERE s.principal_paid<>COALESCE(x.principal_paid,0) OR s.interest_paid<>COALESCE(x.interest_paid,0)
         OR s.penalty_paid<>COALESCE(x.penalty_paid,0) OR s.charges_paid<>COALESCE(x.charges_paid,0)) THEN
    SIGNAL SQLSTATE '45000' SET MESSAGE_TEXT='Installment totals do not match allocations. Reconcile first.';
  END IF;

  CREATE TABLE borrower_guarantors (
    borrower_id VARCHAR(64) NOT NULL,
    position_no INT NOT NULL,
    full_name VARCHAR(100) NOT NULL,
    contact VARCHAR(80) NOT NULL,
    PRIMARY KEY (borrower_id,position_no),
    CONSTRAINT fk_guarantor_profile FOREIGN KEY (borrower_id) REFERENCES borrowers(id) ON DELETE CASCADE
  ) ENGINE=InnoDB;
  INSERT INTO borrower_guarantors(borrower_id,position_no,full_name,contact)
    SELECT borrower_id,1,guarantor_name,guarantor_contact FROM borrower_details
    WHERE CHAR_LENGTH(guarantor_name)>0 OR CHAR_LENGTH(guarantor_contact)>0;

  ALTER TABLE loan_payments ADD COLUMN payment_type VARCHAR(30) NULL;
  UPDATE loan_payments p JOIN
    (SELECT payment_id,MIN(payment_type) AS kind FROM loan_payment_allocations GROUP BY payment_id) x
    ON x.payment_id=p.id SET p.payment_type=x.kind;
  ALTER TABLE loan_payments MODIFY payment_type VARCHAR(30) NOT NULL;
  ALTER TABLE loan_payment_allocations DROP COLUMN payment_type;

  ALTER TABLE loan_applications ADD COLUMN loan_product_id VARCHAR(64) NULL;
  UPDATE loan_applications a JOIN loan_products p ON p.name=a.loan_product
    LEFT JOIN borrowers b ON b.account_id=a.borrower_account_id
    SET a.loan_product_id=p.id,a.profile_id=COALESCE(a.profile_id,b.id);
  ALTER TABLE loan_applications DROP FOREIGN KEY fk_application_profile,
    DROP FOREIGN KEY fk_applications_borrower;
  ALTER TABLE loan_applications
    DROP COLUMN borrower_account_id, DROP COLUMN loan_product,
    CHANGE COLUMN borrower_name name_at_submission VARCHAR(100) NOT NULL,
    MODIFY profile_id VARCHAR(64) NOT NULL, MODIFY loan_product_id VARCHAR(64) NOT NULL,
    ADD CONSTRAINT fk_application_profile FOREIGN KEY (profile_id) REFERENCES borrowers(id) ON DELETE RESTRICT,
    ADD CONSTRAINT fk_application_product FOREIGN KEY (loan_product_id) REFERENCES loan_products(id) ON DELETE RESTRICT;
  ALTER TABLE borrowers DROP COLUMN account_username, DROP COLUMN is_archived;
  ALTER TABLE loan_disbursements DROP COLUMN application_reference;
  ALTER TABLE loan_payment_schedule DROP INDEX ix_schedule_due_status,
    DROP COLUMN principal_paid, DROP COLUMN interest_paid, DROP COLUMN penalty_paid, DROP COLUMN charges_paid,
    DROP COLUMN status, ADD INDEX ix_schedule_due (due_date);
  ALTER TABLE borrower_details DROP COLUMN guarantor_name, DROP COLUMN guarantor_contact;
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

  INSERT INTO app_migrations(migration_key,completed_at) VALUES('007_database_normalization',NOW());
END$$
CALL cashabay_migrate_007()$$
DROP PROCEDURE cashabay_migrate_007$$
DELIMITER ;

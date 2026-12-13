USE cashabay_lending;

CREATE TABLE IF NOT EXISTS loan_payment_schedule (
  id VARCHAR(64) NOT NULL PRIMARY KEY,
  loan_application_id VARCHAR(64) NOT NULL,
  installment_no INT NOT NULL,
  due_date DATE NOT NULL,
  principal_due DECIMAL(14,2) NOT NULL,
  interest_due DECIMAL(14,2) NOT NULL,
  penalty_due DECIMAL(14,2) NOT NULL DEFAULT 0,
  charges_due DECIMAL(14,2) NOT NULL DEFAULT 0,
  principal_paid DECIMAL(14,2) NOT NULL DEFAULT 0,
  interest_paid DECIMAL(14,2) NOT NULL DEFAULT 0,
  penalty_paid DECIMAL(14,2) NOT NULL DEFAULT 0,
  charges_paid DECIMAL(14,2) NOT NULL DEFAULT 0,
  status VARCHAR(24) NOT NULL DEFAULT 'Upcoming',
  UNIQUE KEY uq_schedule_installment (loan_application_id,installment_no),
  INDEX ix_schedule_due_status (due_date,status),
  CONSTRAINT fk_schedule_application FOREIGN KEY (loan_application_id)
    REFERENCES loan_applications(id) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

CREATE TABLE IF NOT EXISTS loan_payment_allocations (
  payment_id VARCHAR(64) NOT NULL,
  installment_id VARCHAR(64) NOT NULL,
  payment_type VARCHAR(30) NOT NULL,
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

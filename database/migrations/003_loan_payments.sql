USE cashabay_lending;

CREATE TABLE IF NOT EXISTS loan_payments (
  id VARCHAR(64) NOT NULL PRIMARY KEY,
  reference VARCHAR(64) NOT NULL UNIQUE,
  loan_application_id VARCHAR(64) NOT NULL,
  amount DECIMAL(14,2) NOT NULL,
  payment_method VARCHAR(30) NOT NULL,
  paid_at DATETIME NOT NULL,
  recorded_by VARCHAR(100) NOT NULL,
  INDEX ix_loan_payments_application_date (loan_application_id,paid_at),
  CONSTRAINT fk_loan_payments_application FOREIGN KEY (loan_application_id)
    REFERENCES loan_applications(id) ON DELETE RESTRICT ON UPDATE CASCADE
) ENGINE=InnoDB;

USE cashabay_lending;

CREATE TABLE IF NOT EXISTS loan_disbursements (
  id VARCHAR(64) NOT NULL PRIMARY KEY,
  reference VARCHAR(64) NOT NULL UNIQUE,
  application_id VARCHAR(64) NOT NULL UNIQUE,
  application_reference VARCHAR(64) NOT NULL,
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

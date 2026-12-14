USE cashabay_lending;
CREATE TABLE IF NOT EXISTS borrower_blacklist (
    borrower_id VARCHAR(64) PRIMARY KEY,
    listed_at DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    reason VARCHAR(500) NOT NULL,
    FOREIGN KEY (borrower_id) REFERENCES borrowers(id)
) ENGINE=InnoDB;

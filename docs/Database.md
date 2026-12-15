# Cash-A-Bay database

The diagram describes the schema after migration 007. The column catalog below preserves exact MySQL types and defaults. PK and FK lists can be composite. Snapshot names and audit identifiers are historical values.

## Third normal form (3NF)

The schema contains 20 base tables and three read views. The design uses the following business rules. See [migration and backup steps](../database/README.md) before upgrading.

| Record | What identifies it | Where dependent facts live |
|---|---|---|
| Customer | Borrower ID | An optional unique account link supplies the current username. The archive date determines whether the profile is archived. A customer without a login can still have loans. |
| Guarantor entry | Borrower ID and position | Each entry holds a name and contact for that borrower. Neither value identifies a person across borrowers. Each borrower can have zero or more entries. |
| Application | Application ID or unique reference | Required profile and product IDs identify the borrower and product. The account comes from the profile. Product names can change without breaking the link. |
| Product term or document | Product ID and month count or document name | Each allowed choice has one row. Application document reviews use the full application and document key. |
| Disbursement | Release ID, unique release reference or unique application ID | The application supplies its reference. The release records the actual terms agreed at that time. |
| Receipt | Payment ID or unique receipt reference | Payment type, payment method, amount received and date belong to the receipt even when it covers several installments. |
| Allocation | Payment ID and installment ID | Only the four component amounts belong to the pair. A payment type would depend on just one half of this key. |
| Installment | Installment ID or loan ID and installment number | The schedule holds due dates, amounts due and assessed penalties. Paid amounts come from the allocation ledger. Status comes from the balance, date and applicable grace period. |

These choices separate repeated entries into rows (1NF), remove facts that depend on only part of a composite key (2NF), and avoid storing current attributes reached through another non-key attribute (3NF).

**Historical values.** The application records the name at submission. Disbursements preserve the printed borrower name, product label, rate, fees and agreed amounts. Staff audit names and recorded-by values describe the event. These values must survive later edits to accounts and products. Current application status is the workflow state. Status history records transitions and notes, including events that do not change that state.

### Read views

- `loan_application_details` resolves the linked account and current product name. Borrower-facing queries still filter by the signed-in account ID.
- `installment_payments` sums principal, interest, penalty and charge allocations for each installment.
- `loan_installment_balances` includes unpaid installments with zero paid, and calculates status using the database date. The application assesses penalties and handles backdated previews. Keep database and client dates aligned.

The views use invoker privileges. They provide reusable queries, while authorization remains the responsibility of the caller.

## Entity relationships

```mermaid
erDiagram
    user_accounts {
        VARCHAR id PK
        VARCHAR username
        VARCHAR display_name
        VARCHAR ROLE
        TINYINT is_active
        VARCHAR password_salt
        VARCHAR password_hash
        DATETIME created_at
    }
    borrowers {
        VARCHAR id PK
        VARCHAR account_id FK
        VARCHAR full_name
        TEXT phone
        TEXT email
        TEXT address
        VARCHAR identification_type
        TEXT identification_number
        DATETIME created_at
        DATETIME archived_at
    }
    loan_products {
        VARCHAR calculation_method
        VARCHAR id PK
        VARCHAR name
        VARCHAR interest_type
        DECIMAL annual_interest_rate
        DECIMAL processing_fee
        DECIMAL minimum_amount
        DECIMAL maximum_amount
        TINYINT collateral_required
        INT grace_period_days
        DECIMAL late_penalty_rate
        TINYINT is_active
    }
    loan_product_terms {
        VARCHAR product_id PK, FK
        INT term_months PK
    }
    loan_product_documents {
        VARCHAR product_id PK, FK
        VARCHAR document_name PK
    }
    loan_applications {
        VARCHAR profile_id FK
        VARCHAR officer_id FK
        VARCHAR id PK
        VARCHAR reference
        VARCHAR name_at_submission
        VARCHAR loan_product_id FK
        DECIMAL requested_amount
        VARCHAR purpose
        INT term_months
        DATE desired_release_date
        VARCHAR co_maker
        VARCHAR collateral_notes
        VARCHAR status
        DATETIME submitted_at
        VARCHAR review_notes
    }
    loan_application_documents {
        VARCHAR application_id PK, FK
        VARCHAR document_name PK
    }
    loan_application_document_reviews {
        VARCHAR application_id PK, FK
        VARCHAR document_name PK, FK
        VARCHAR verification_status
        VARCHAR verification_notes
        DATETIME verified_at
    }
    loan_application_status_history {
        BIGINT id PK
        VARCHAR application_id FK
        VARCHAR previous_status
        VARCHAR new_status
        DATETIME changed_at
        VARCHAR notes
    }
    loan_disbursements {
        VARCHAR calculation_method
        DECIMAL daily_penalty_rate
        INT grace_days
        VARCHAR id PK
        VARCHAR reference
        VARCHAR application_id FK
        VARCHAR borrower_name
        VARCHAR loan_product
        VARCHAR interest_type
        DECIMAL principal
        DECIMAL annual_interest_rate
        DECIMAL service_charge
        DECIMAL monthly_installment
        DECIMAL total_payable
        INT term_months
        DATETIME disbursed_at
        VARCHAR recorded_by
    }
    loan_payments {
        VARCHAR id PK
        VARCHAR reference
        VARCHAR loan_application_id FK
        DECIMAL amount
        VARCHAR payment_type
        VARCHAR payment_method
        DATETIME paid_at
        VARCHAR recorded_by
    }
    loan_payment_schedule {
        DECIMAL carried_penalty
        VARCHAR id PK
        VARCHAR loan_application_id FK
        INT installment_no
        DATE due_date
        DECIMAL principal_due
        DECIMAL interest_due
        DECIMAL penalty_due
        DECIMAL charges_due
    }
    loan_payment_allocations {
        VARCHAR payment_id PK, FK
        VARCHAR installment_id PK, FK
        DECIMAL interest_amount
        DECIMAL principal_amount
        DECIMAL penalty_amount
        DECIMAL charges_amount
    }
    loan_receipt_sequences {
        INT receipt_year PK
        BIGINT last_number
    }
    app_migrations {
        VARCHAR migration_key PK
        DATETIME completed_at
    }
    borrower_blacklist {
        VARCHAR borrower_id PK, FK
        DATETIME listed_at
        VARCHAR reason
    }
    borrower_details {
        VARCHAR borrower_id PK, FK
        VARCHAR employer
        DECIMAL monthly_income
        DATE employed_since
        TINYINT vip
    }
    lending_settings {
        INT id PK
        DECIMAL officer_limit
    }
    staff_audit {
        BIGINT id PK
        VARCHAR actor_id
        VARCHAR actor_name
        VARCHAR event_type
        VARCHAR subject_id
        VARCHAR details
        DATETIME created_at
    }
    borrower_guarantors {
        VARCHAR borrower_id PK, FK
        INT position_no PK
        VARCHAR full_name
        VARCHAR contact
    }
    user_accounts |o--o| borrowers : "account_id"
    loan_products ||--o{ loan_product_terms : "product_id"
    loan_products ||--o{ loan_product_documents : "product_id"
    borrowers ||--o{ loan_applications : "profile_id"
    user_accounts |o--o{ loan_applications : "officer_id"
    loan_products ||--o{ loan_applications : "loan_product_id"
    loan_applications ||--o{ loan_application_documents : "application_id"
    loan_application_documents ||--o| loan_application_document_reviews : "application_id,document_name"
    loan_applications ||--o{ loan_application_status_history : "application_id"
    loan_applications ||--o| loan_disbursements : "application_id"
    loan_applications ||--o{ loan_payments : "loan_application_id"
    loan_applications ||--o{ loan_payment_schedule : "loan_application_id"
    loan_payments ||--o{ loan_payment_allocations : "payment_id"
    loan_payment_schedule ||--o{ loan_payment_allocations : "installment_id"
    borrowers ||--o| borrower_blacklist : "borrower_id"
    borrowers ||--o| borrower_details : "borrower_id"
    borrowers ||--o{ borrower_guarantors : "borrower_id"
```

## user_accounts

| Column | MySQL definition | Key |
|---|---|---|
| id | `VARCHAR(64) NOT NULL PRIMARY KEY` | PK |
| username | `VARCHAR(50) NOT NULL UNIQUE` |  |
| display_name | `VARCHAR(100) NOT NULL` |  |
| ROLE | `VARCHAR(30) NOT NULL` |  |
| is_active | `TINYINT(1) NOT NULL DEFAULT 1` |  |
| password_salt | `VARCHAR(128) NOT NULL` |  |
| password_hash | `VARCHAR(128) NOT NULL` |  |
| created_at | `DATETIME NOT NULL` |  |

## borrowers

| Column | MySQL definition | Key |
|---|---|---|
| id | `VARCHAR(64) NOT NULL PRIMARY KEY` | PK |
| account_id | `VARCHAR(64) NULL UNIQUE` | FK |
| full_name | `VARCHAR(100) NOT NULL` |  |
| phone | `TEXT NULL` |  |
| email | `TEXT NULL` |  |
| address | `TEXT NULL` |  |
| identification_type | `VARCHAR(50) NULL` |  |
| identification_number | `TEXT NULL` |  |
| created_at | `DATETIME NOT NULL` |  |
| archived_at | `DATETIME NULL` |  |

## loan_products

| Column | MySQL definition | Key |
|---|---|---|
| calculation_method | `VARCHAR(20) NOT NULL DEFAULT 'Diminishing'` |  |
| id | `VARCHAR(64) NOT NULL PRIMARY KEY` | PK |
| name | `VARCHAR(80) NOT NULL UNIQUE` |  |
| interest_type | `VARCHAR(20) NOT NULL` |  |
| annual_interest_rate | `DECIMAL(7,4) NOT NULL` |  |
| processing_fee | `DECIMAL(7,4) NOT NULL` |  |
| minimum_amount | `DECIMAL(14,2) NOT NULL` |  |
| maximum_amount | `DECIMAL(14,2) NOT NULL` |  |
| collateral_required | `TINYINT(1) NOT NULL DEFAULT 0` |  |
| grace_period_days | `INT NOT NULL DEFAULT 0` |  |
| late_penalty_rate | `DECIMAL(7,4) NOT NULL DEFAULT 0` |  |
| is_active | `TINYINT(1) NOT NULL DEFAULT 1` |  |

## loan_product_terms

| Column | MySQL definition | Key |
|---|---|---|
| product_id | `VARCHAR(64) NOT NULL` | PK, FK |
| term_months | `INT NOT NULL` | PK |

## loan_product_documents

| Column | MySQL definition | Key |
|---|---|---|
| product_id | `VARCHAR(64) NOT NULL` | PK, FK |
| document_name | `VARCHAR(120) NOT NULL` | PK |

## loan_applications

| Column | MySQL definition | Key |
|---|---|---|
| profile_id | `VARCHAR(64) NOT NULL` | FK |
| officer_id | `VARCHAR(64) NULL` | FK |
| id | `VARCHAR(64) NOT NULL PRIMARY KEY` | PK |
| reference | `VARCHAR(64) NOT NULL UNIQUE` |  |
| name_at_submission | `VARCHAR(100) NOT NULL` |  |
| loan_product_id | `VARCHAR(64) NOT NULL` | FK |
| requested_amount | `DECIMAL(14,2) NOT NULL` |  |
| purpose | `VARCHAR(500) NOT NULL` |  |
| term_months | `INT NOT NULL` |  |
| desired_release_date | `DATE NOT NULL` |  |
| co_maker | `VARCHAR(150) NULL` |  |
| collateral_notes | `VARCHAR(500) NULL` |  |
| status | `VARCHAR(30) NOT NULL DEFAULT 'Pending'` |  |
| submitted_at | `DATETIME NOT NULL` |  |
| review_notes | `VARCHAR(1000) NULL` |  |

## loan_application_documents

| Column | MySQL definition | Key |
|---|---|---|
| application_id | `VARCHAR(64) NOT NULL` | PK, FK |
| document_name | `VARCHAR(120) NOT NULL` | PK |

## loan_application_document_reviews

| Column | MySQL definition | Key |
|---|---|---|
| application_id | `VARCHAR(64) NOT NULL` | PK, FK |
| document_name | `VARCHAR(120) NOT NULL` | PK, FK |
| verification_status | `VARCHAR(30) NOT NULL DEFAULT 'Pending'` |  |
| verification_notes | `VARCHAR(500) NULL` |  |
| verified_at | `DATETIME NULL` |  |

## loan_application_status_history

| Column | MySQL definition | Key |
|---|---|---|
| id | `BIGINT NOT NULL AUTO_INCREMENT PRIMARY KEY` | PK |
| application_id | `VARCHAR(64) NOT NULL` | FK |
| previous_status | `VARCHAR(30) NULL` |  |
| new_status | `VARCHAR(30) NOT NULL` |  |
| changed_at | `DATETIME NOT NULL` |  |
| notes | `VARCHAR(1000) NULL` |  |

## loan_disbursements

| Column | MySQL definition | Key |
|---|---|---|
| calculation_method | `VARCHAR(20) NOT NULL DEFAULT 'Diminishing'` |  |
| daily_penalty_rate | `DECIMAL(7,4) NULL` |  |
| grace_days | `INT NOT NULL DEFAULT 0` |  |
| id | `VARCHAR(64) NOT NULL PRIMARY KEY` | PK |
| reference | `VARCHAR(64) NOT NULL UNIQUE` |  |
| application_id | `VARCHAR(64) NOT NULL UNIQUE` | FK |
| borrower_name | `VARCHAR(100) NOT NULL` |  |
| loan_product | `VARCHAR(80) NOT NULL` |  |
| interest_type | `VARCHAR(20) NOT NULL` |  |
| principal | `DECIMAL(14,2) NOT NULL` |  |
| annual_interest_rate | `DECIMAL(7,4) NOT NULL` |  |
| service_charge | `DECIMAL(14,2) NOT NULL` |  |
| monthly_installment | `DECIMAL(14,2) NOT NULL` |  |
| total_payable | `DECIMAL(14,2) NOT NULL` |  |
| term_months | `INT NOT NULL` |  |
| disbursed_at | `DATETIME NOT NULL` |  |
| recorded_by | `VARCHAR(100) NOT NULL` |  |

## loan_payments

| Column | MySQL definition | Key |
|---|---|---|
| id | `VARCHAR(64) NOT NULL PRIMARY KEY` | PK |
| reference | `VARCHAR(64) NOT NULL UNIQUE` |  |
| loan_application_id | `VARCHAR(64) NOT NULL` | FK |
| amount | `DECIMAL(14,2) NOT NULL` |  |
| payment_type | `VARCHAR(30) NOT NULL` |  |
| payment_method | `VARCHAR(30) NOT NULL` |  |
| paid_at | `DATETIME NOT NULL` |  |
| recorded_by | `VARCHAR(100) NOT NULL` |  |

## loan_payment_schedule

| Column | MySQL definition | Key |
|---|---|---|
| carried_penalty | `DECIMAL(14,2) NOT NULL DEFAULT 0` |  |
| id | `VARCHAR(64) NOT NULL PRIMARY KEY` | PK |
| loan_application_id | `VARCHAR(64) NOT NULL` | FK |
| installment_no | `INT NOT NULL` |  |
| due_date | `DATE NOT NULL` |  |
| principal_due | `DECIMAL(14,2) NOT NULL` |  |
| interest_due | `DECIMAL(14,2) NOT NULL` |  |
| penalty_due | `DECIMAL(14,2) NOT NULL DEFAULT 0` |  |
| charges_due | `DECIMAL(14,2) NOT NULL DEFAULT 0` |  |

## loan_payment_allocations

| Column | MySQL definition | Key |
|---|---|---|
| payment_id | `VARCHAR(64) NOT NULL` | PK, FK |
| installment_id | `VARCHAR(64) NOT NULL` | PK, FK |
| interest_amount | `DECIMAL(14,2) NOT NULL DEFAULT 0` |  |
| principal_amount | `DECIMAL(14,2) NOT NULL DEFAULT 0` |  |
| penalty_amount | `DECIMAL(14,2) NOT NULL DEFAULT 0` |  |
| charges_amount | `DECIMAL(14,2) NOT NULL DEFAULT 0` |  |

## loan_receipt_sequences

| Column | MySQL definition | Key |
|---|---|---|
| receipt_year | `INT NOT NULL PRIMARY KEY` | PK |
| last_number | `BIGINT NOT NULL DEFAULT 0` |  |

## app_migrations

| Column | MySQL definition | Key |
|---|---|---|
| migration_key | `VARCHAR(100) NOT NULL PRIMARY KEY` | PK |
| completed_at | `DATETIME NOT NULL` |  |

## borrower_blacklist

| Column | MySQL definition | Key |
|---|---|---|
| borrower_id | `VARCHAR(64) PRIMARY KEY` | PK, FK |
| listed_at | `DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP` |  |
| reason | `VARCHAR(500) NOT NULL` |  |

## borrower_details

| Column | MySQL definition | Key |
|---|---|---|
| borrower_id | `VARCHAR(64) PRIMARY KEY` | PK, FK |
| employer | `VARCHAR(150) NOT NULL` |  |
| monthly_income | `DECIMAL(14,2) NOT NULL` |  |
| employed_since | `DATE NULL` |  |
| vip | `TINYINT(1) NOT NULL DEFAULT 0` |  |

## lending_settings

| Column | MySQL definition | Key |
|---|---|---|
| id | `INT PRIMARY KEY` | PK |
| officer_limit | `DECIMAL(14,2) NOT NULL` |  |

## staff_audit

| Column | MySQL definition | Key |
|---|---|---|
| id | `BIGINT AUTO_INCREMENT PRIMARY KEY` | PK |
| actor_id | `VARCHAR(64) NOT NULL` |  |
| actor_name | `VARCHAR(100) NOT NULL` |  |
| event_type | `VARCHAR(64) NOT NULL` |  |
| subject_id | `VARCHAR(64) NOT NULL` |  |
| details | `VARCHAR(1500) NOT NULL` |  |
| created_at | `DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP` |  |

## borrower_guarantors

| Column | MySQL definition | Key |
|---|---|---|
| borrower_id | `VARCHAR(64) NOT NULL` | PK, FK |
| position_no | `INT NOT NULL` | PK |
| full_name | `VARCHAR(100) NOT NULL` |  |
| contact | `VARCHAR(80) NOT NULL` |  |

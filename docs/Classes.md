# Class diagrams

These diagrams cover the 77 application types in the Debug build, including nested helpers and interfaces. Each section shows declared fields, properties and methods. Generated resources, backing fields, compiler helpers and inherited framework members are omitted. A plus denotes public access. A minus groups nonpublic members. Classes referenced across diagrams appear as related nodes.

```mermaid
classDiagram
LoanApplicationService ..> LoanComputationService
LoanComputationService ..> InterestCalculator
PaymentService ..> PenaltyCalculator
PaymentService ..> LoanComputationService
LoanApplicationManagementForm ..> LoanEvaluationService
LoanApplicationManagementForm ..> StaffStore
StaffStore ..> CreditScoreCalculator
StaffStore ..> MySqlDatabase
MainForm ..> Dashboard
ReportsForm ..> Reports
LoanApplication "1" --> "0..1" LoanDisbursement
LoanDisbursement "1" --> "*" LoanInstallment
PaymentRecord "1" --> "*" PaymentAllocation
PaymentAllocation "*" --> "1" LoanInstallment
```

## Core · UserAccount and related types

```mermaid
classDiagram
    class UserAccount {
        +String Id
        +String Username
        +String DisplayName
        +String Role
        +Boolean IsActive
        +String PasswordSalt
        +String PasswordHash
        +DateTime CreatedAt
    }
    class BorrowerProfile {
        +String Id
        +String AccountId
        +String AccountUsername
        +String FullName
        +String Phone
        +String Email
        +String Address
        +String IdentificationType
        +String IdentificationNumber
        +Boolean IsArchived
        +DateTime CreatedAt
        +Nullable~DateTime~ ArchivedAt
    }
    class IBorrowerRepository {
        +LoadAll() IList~BorrowerProfile~
        +SaveAll(IList~BorrowerProfile~ borrowers) Void
    }
    class BorrowerService {
        -IBorrowerRepository repository
        +GetBorrowers(Boolean includeArchived) IList~BorrowerProfile~
        +SyncRegisteredBorrowers(IEnumerable~UserAccount~ accounts) Void
        +Save(BorrowerProfile profile) Void
        +SetArchived(String id, Boolean archived) Void
    }
    class LoanApplication {
        +String Id
        +String Reference
        +String OfficerId
        +String ProfileId
        +String BorrowerAccountId
        +String BorrowerName
        +String LoanProductId
        +String LoanProduct
        +Decimal RequestedAmount
        +String Purpose
        +Int32 TermMonths
        +DateTime DesiredReleaseDate
        +String CoMaker
        +String CollateralNotes
        +String Status
        +DateTime SubmittedAt
        +String ReviewNotes
        +List~String~ DocumentsProvided
    }
    class LoanDisbursement {
        +String Id
        +String Reference
        +String ApplicationId
        +String ApplicationReference
        +String BorrowerName
        +String LoanProduct
        +String CalculationMethod
        +String InterestType
        +Nullable~Decimal~ DailyPenaltyRate
        +Int32 GraceDays
        +Decimal Principal
        +Decimal AnnualInterestRate
        +Decimal ServiceCharge
        +Decimal MonthlyInstallment
        +Decimal TotalPayable
        +Int32 TermMonths
        +DateTime DisbursedAt
        +String RecordedBy
    }
BorrowerService --> IBorrowerRepository
```

## Core · ILoanApplicationRepository and related types

```mermaid
classDiagram
    class ILoanApplicationRepository {
        +LoadAll() IList~LoanApplication~
        +SaveAll(IList~LoanApplication~ applications) Void
        +SetDocumentVerification(String applicationId, String documentName, String status, String notes) Void
        +GetDocumentVerification(String applicationId) IDictionary~String_String~
        +GetStatusHistory(String applicationId) IList~String~
        +GetDisbursements() IList~LoanDisbursement~
        +RecordDisbursement(LoanDisbursement disbursement, String previousStatus, String notes) Void
    }
    class LoanApplicationService {
        -ILoanApplicationRepository repository
        -LoanProductService products
        +GetAll() IList~LoanApplication~
        +GetForBorrower(String accountId) IList~LoanApplication~
        +Submit(LoanApplication application) LoanApplication
        +VerifyDocument(String applicationId, String documentName, Boolean verified, String notes) Void
        +GetDocumentVerification(String applicationId) IDictionary~String_String~
        +GetStatusHistory(String applicationId) IList~String~
        +GetDisbursements() IList~LoanDisbursement~
        +PrepareDisbursement(String applicationId, String recordedBy, Boolean conditionsConfirmed) LoanDisbursement
        +SaveDisbursement(LoanDisbursement disbursement) Void
    }
    class PaymentRecord {
        +String Id
        +String Reference
        +String LoanApplicationId
        +String LoanReference
        +String BorrowerName
        +Decimal Amount
        +String Method
        +String PaymentType
        +Decimal InterestAllocated
        +Decimal PrincipalAllocated
        +Decimal PenaltyAllocated
        +Decimal ChargesAllocated
        +Decimal BalanceAfter
        +DateTime PaidAt
        +String RecordedBy
    }
    class IPaymentRepository {
        +GetForBorrower(String accountId) IList~PaymentRecord~
        +GetForApplication(String applicationId) IList~PaymentRecord~
        +GetSchedule(String applicationId) IList~LoanInstallment~
        +GetDisbursement(String applicationId) LoanDisbursement
        +CreateScheduleIfMissing(IList~LoanInstallment~ schedule) Void
        +UpdateScheduleState(IList~LoanInstallment~ schedule) Void
        +Record(PaymentRecord payment, IList~PaymentAllocation~ allocations, IList~LoanInstallment~ schedule) Void
    }
    class PaymentService {
        -IPaymentRepository repository
        -LoanApplicationService applications
        -LoanProductService products
        +GetForBorrower(String accountId) IList~PaymentRecord~
        +GetForApplication(String applicationId) IList~PaymentRecord~
        +GetSchedule(LoanApplication application, Nullable~DateTime~ asOf) IList~LoanInstallment~
        +GetOutstandingBalance(LoanApplication application) Decimal
        +PreviewPayment(String applicationId, Decimal amount, String method, DateTime paidAt, String recordedBy, Boolean advancePayment, Boolean earlySettlement) PaymentRecord
        +RecordPayment(String applicationId, Decimal amount, String method, DateTime paidAt, String recordedBy, Boolean advancePayment, Boolean earlySettlement) PaymentRecord
        -PreparePayment(String applicationId, Decimal amount, String method, DateTime paidAt, String recordedBy, Boolean advancePayment, Boolean earlySettlement, IList`1& schedule, IList`1& allocations) PaymentRecord
        -Allocate(Decimal amount, IList~LoanInstallment~ schedule) List~PaymentAllocation~
        -AllocateToInstallment(Decimal& remaining, Decimal available, Action~Decimal~ assign) Void
        -RefreshStatus(IList~LoanInstallment~ schedule, DateTime asOf, Int32 graceDays, Decimal penaltyRate, Boolean daily) Void
    }
    class LoanInstallment {
        +String Id
        +String LoanApplicationId
        +Int32 InstallmentNumber
        +DateTime DueDate
        +Decimal PrincipalDue
        +Decimal InterestDue
        +Decimal CarriedPenalty
        +Decimal PenaltyDue
        +Decimal ChargesDue
        +Decimal PrincipalPaid
        +Decimal InterestPaid
        +Decimal PenaltyPaid
        +Decimal ChargesPaid
        +String Status
        +List~PaymentPortion~ Portions
        +Int32 DaysPastDue
        +Decimal TotalDue
        +Decimal TotalPaid
        +Decimal Balance
    }
LoanApplicationService --> ILoanApplicationRepository
LoanApplicationService --> LoanProductService
PaymentService --> IPaymentRepository
PaymentService --> LoanApplicationService
PaymentService --> LoanProductService
```

## Core · PaymentPortion and related types

```mermaid
classDiagram
    class PaymentPortion {
        +DateTime Date
        +Decimal Amount
    }
    class PenaltyCalculator {
        +Calculate(LoanInstallment item, Decimal unpaid, DateTime graceEnd, Decimal rate, Boolean daily) Decimal
    }
    class PaymentAllocation {
        +String InstallmentId
        +Decimal Interest
        +Decimal Principal
        +Decimal Penalty
        +Decimal Charges
        +Decimal Total
    }
    class LoanAssessment {
        +Nullable~Int32~ Score
        +String Rating
        +Int32 ExistingApplications
        +IList~String~ History
        +IList~String~ ScoreFactors
        +Int32 ApprovalLevel
        +String ApprovalLevelName
        +String Limitation
    }
    class LoanEvaluationService {
        +Assess(LoanApplication application, IEnumerable~LoanApplication~ history, CreditScore credit, Decimal limit) LoanAssessment
    }
    class AmortizationRow {
        +Int32 Installment
        +Decimal Payment
        +Decimal Principal
        +Decimal Interest
        +Decimal Balance
    }

```

## Core · LoanComputation and related types

```mermaid
classDiagram
    class LoanComputation {
        +Decimal Principal
        +Decimal AnnualRate
        +Decimal ServiceCharge
        +Decimal MonthlyPayment
        +Decimal TotalInterest
        +Decimal TotalPayable
        +IList~AmortizationRow~ Schedule
    }
    class InterestCalculator {
        +StringArray Methods
        +For(String method) InterestCalculator
        -Money(Decimal n) Decimal
        -Growth(Decimal rate, Int32 months) Decimal
        +Generate(Decimal principal, Decimal rate, Int32 months) IEnumerable~AmortizationRow~
    }
    class LoanComputationService {
        +Calculate(Decimal principal, Decimal annualRatePercent, Decimal serviceChargePercent, Int32 months, String method) LoanComputation
    }
    class LoanProduct {
        +String Id
        +String Name
        +String CalculationMethod
        +String InterestType
        +Decimal AnnualInterestRate
        +Decimal ProcessingFee
        +Decimal MinimumAmount
        +Decimal MaximumAmount
        +List~Int32~ TermsMonths
        +List~String~ RequiredDocuments
        +Boolean CollateralRequired
        +Int32 GracePeriodDays
        +Decimal LatePenaltyRate
        +Boolean IsActive
    }
    class ILoanProductRepository {
        +LoadAll() IList~LoanProduct~
        +SaveAll(IList~LoanProduct~ products) Void
    }
    class LoanProductService {
        -ILoanProductRepository repository
        +GetProducts(Boolean activeOnly) IList~LoanProduct~
        +Save(LoanProduct product) Void
        +ValidateApplication(String productId, Decimal amount, Int32 term) LoanProduct
        -CreateDefaults() List~LoanProduct~
    }
LoanProductService --> ILoanProductRepository
```

## Core · IUserRepository and related types

```mermaid
classDiagram
    class IUserRepository {
        +LoadAll() IList~UserAccount~
        +SaveAll(IList~UserAccount~ users) Void
    }
    class UserService {
        -IUserRepository repository
        -Int32 SaltSize
        -Int32 HashSize
        -Int32 Iterations
        +GetUsers() IList~UserAccount~
        +HasUsers() Boolean
        +HasAdministrator() Boolean
        +Authenticate(String username, String password) UserAccount
        +CreateFirstAdministrator(String username, String displayName, String password) UserAccount
        +RegisterBorrower(String username, String displayName, String password) UserAccount
        +CreateStaffUser(String username, String displayName, String role, String password) UserAccount
        -CreateUser(String username, String displayName, String role, String password, Boolean isActive) UserAccount
        +SetUserActive(String id, Boolean isActive) Void
        +DeleteUser(String id) Void
        -ValidateDetails(String username, String displayName, String role) Void
        -ValidatePassword(String password) Void
        -EnsureUniqueUsername(IEnumerable~UserAccount~ users, String username, String exceptId) Void
        -HashPassword(String password, ByteArray salt) String
        -VerifyPassword(String password, String saltText, String hashText) Boolean
    }
    class User {
        +Boolean CanManage
        +Boolean CanReview
        +Boolean CanCollect
        +From(String role) User
    }
    class Admin {
        +Boolean CanManage
        +Boolean CanReview
        +Boolean CanCollect
    }
    class LoanOfficer {
        +Boolean CanReview
    }
    class Cashier {
        +Boolean CanCollect
    }
UserService --> IUserRepository
User <|-- Admin
User <|-- LoanOfficer
User <|-- Cashier
```

## Core · Borrower and related types

```mermaid
classDiagram
    class Borrower {

    }
    class Guarantor {
        +String Name
        +String Contact
    }
    class CustomerDetails {
        +String Employer
        +Decimal Income
        +Nullable~DateTime~ Since
        +List~Guarantor~ Guarantors
        +String Category
        +String Reason
    }
    class CreditScore {
        +Nullable~Int32~ Points
        +Nullable~Decimal~ History
        +Nullable~Decimal~ Utilization
        +Nullable~Decimal~ Length
        +Nullable~Decimal~ Stability
        +Factors() IList~String~
        -Display(Nullable~Decimal~ value) String
    }
    class CreditScoreCalculator {
        +Calculate(Int32 due, Int32 onTime, Decimal principal, Decimal outstanding, Nullable~Int32~ months, Nullable~Int32~ employmentMonths) CreditScore
        -Scale(Nullable~Int32~ months, Int32 full) Nullable~Decimal~
    }
    class InterestCalculator_Declining {
        +Generate(Decimal principal, Decimal rate, Int32 months) IEnumerable~AmortizationRow~
    }
User <|-- Borrower
CustomerDetails "1" --> "0..*" Guarantor
InterestCalculator <|-- InterestCalculator_Declining
```

## Core · InterestCalculator_Simple and related types

```mermaid
classDiagram
    class InterestCalculator_Simple {
        -Interest(Decimal principal, Decimal rate, Int32 months) Decimal
        +Generate(Decimal principal, Decimal rate, Int32 months) IEnumerable~AmortizationRow~
    }
    class InterestCalculator_Compounded {
        -Interest(Decimal principal, Decimal rate, Int32 months) Decimal
    }
InterestCalculator <|-- InterestCalculator_Simple
InterestCalculator_Simple <|-- InterestCalculator_Compounded
```

## Data · Dashboard and related types

```mermaid
classDiagram
    class Dashboard {
        +ObjectArray Metrics
        +DataTable Activity
        +Int32Array Aging
        +Int32Array ActivityCounts
        +Int32 AffectedAccounts
        -String DueLoans
        -String DueDate
        -String Overdue
        -String Today
        -String Collections
        -String Applications
        -String Transactions
        -LoadCharts(MySqlCommand command, Dashboard result, String role) Void
        +Load(UserAccount user) Dashboard
    }
    class Reports {
        +IEnumerable~String~ Names
        -Dictionary~String_String~ Queries
        +UsesPeriod(String name) Boolean
        +Allowed(String role, String name) Boolean
        +Read(String accountId, String name, DateTime start, DateTime end, Decimal rate) DataTable
    }
    class MySqlDatabase {
        +Open() MySqlConnection
    }
    class MySqlUserRepository {
        +LoadAll() IList~UserAccount~
        +SaveAll(IList~UserAccount~ users) Void
    }
    class MySqlBorrowerRepository {
        +LoadAll() IList~BorrowerProfile~
        +SaveAll(IList~BorrowerProfile~ borrowers) Void
    }
    class MySqlLoanApplicationRepository {
        +LoadAll() IList~LoanApplication~
        +SetDocumentVerification(String applicationId, String documentName, String status, String notes) Void
        +GetStatusHistory(String applicationId) IList~String~
        +GetDocumentVerification(String applicationId) IDictionary~String_String~
        +GetDisbursements() IList~LoanDisbursement~
        +RecordDisbursement(LoanDisbursement disbursement, String previousStatus, String notes) Void
        +SaveAll(IList~LoanApplication~ apps) Void
    }
IUserRepository <|.. MySqlUserRepository
IBorrowerRepository <|.. MySqlBorrowerRepository
ILoanApplicationRepository <|.. MySqlLoanApplicationRepository
```

## Data · MySqlPaymentRepository and related types

```mermaid
classDiagram
    class MySqlPaymentRepository {
        +GetForBorrower(String accountId) IList~PaymentRecord~
        +GetForApplication(String applicationId) IList~PaymentRecord~
        -Load(String filter, String parameter, String value) IList~PaymentRecord~
        +GetSchedule(String applicationId) IList~LoanInstallment~
        +GetDisbursement(String applicationId) LoanDisbursement
        -InsertSchedule(MySqlConnection c, MySqlTransaction tx, IEnumerable~LoanInstallment~ schedule) Void
        +CreateScheduleIfMissing(IList~LoanInstallment~ schedule) Void
        +UpdateScheduleState(IList~LoanInstallment~ schedule) Void
        -SaveScheduleState(MySqlConnection c, MySqlTransaction tx, IList~LoanInstallment~ schedule, Boolean posting) Void
        +Record(PaymentRecord payment, IList~PaymentAllocation~ allocations, IList~LoanInstallment~ schedule) Void
    }
    class MySqlLoanProductRepository {
        +LoadAll() IList~LoanProduct~
        +SaveAll(IList~LoanProduct~ products) Void
    }
    class StaffStore {
        -Run(UserAccount actor, Boolean adminOnly, Func~MySqlCommand_T~ action) T
        -Audit(MySqlCommand q, String action, String details) Void
        +Limit(UserAccount user) Decimal
        +Log(UserAccount user) DataTable
        +SetLimit(UserAccount user, Decimal amount) Void
        +Details(UserAccount user, String id) CustomerDetails
        +SaveDetails(UserAccount user, String id, CustomerDetails d) Void
        +Score(UserAccount user, LoanApplication app) CreditScore
        +Receive(UserAccount user, String id, String name) Void
        +Assign(UserAccount user, String id, String username) Void
        +Decide(UserAccount user, LoanApplication app, String status, String notes) Void
        +Defer(UserAccount user, String id, Int32 months, String reason) Void
    }
    class CustomerPrivacy {
        -String Prefix
        -Key(Int32 offset) ByteArray
        -Sign(String context, ByteArray data, Int32 length) ByteArray
        +Protect(String context, String value) Object
        +Reveal(String context, String value) String
    }
IPaymentRepository <|.. MySqlPaymentRepository
ILoanProductRepository <|.. MySqlLoanProductRepository
```

## UI · LoginForm and related types

```mermaid
classDiagram
    class LoginForm {
        -UserService users
        -IContainer components
        -Panel brandPanel
        -Panel signInPanel
        -Label brandNameLabel
        -Label brandCaptionLabel
        -Label brandDescriptionLabel
        -Label titleLabel
        -Label subtitleLabel
        -Label usernameLabel
        -TextBox usernameTextBox
        -Label passwordLabel
        -TextBox passwordTextBox
        -CheckBox showPasswordCheckBox
        -Label messageLabel
        -Button signInButton
        -LinkLabel registerLink
        -ConfigureFirstRun() Void
        -ShowPasswordCheckBox_CheckedChanged(Object sender, EventArgs e) Void
        -SignInButton_Click(Object sender, EventArgs e) Void
        -OpenWorkspace(UserAccount account) Void
        -ConfigureSignInMode() Void
        -RegisterLink_LinkClicked(Object sender, LinkLabelLinkClickedEventArgs e) Void
        -Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class BorrowerRegistrationForm {
        +String Username
        +String FullName
        -UserService users
        -IContainer components
        -TableLayoutPanel layoutPanel
        -Panel contentPanel
        -FlowLayoutPanel buttonPanel
        -Label titleLabel
        -Label subtitleLabel
        -Label firstNameLabel
        -Label middleNameLabel
        -Label lastNameLabel
        -Label usernameLabel
        -Label passwordLabel
        -Label confirmLabel
        -Label statusLabel
        -TextBox firstNameBox
        -TextBox middleNameBox
        -TextBox lastNameBox
        -TextBox usernameBox
        -TextBox passwordBox
        -TextBox confirmBox
        -CheckBox showPasswordCheckBox
        -Button registerButton
        -Button cancelButton
        -ShowPasswordCheckBox_CheckedChanged(Object sender, EventArgs e) Void
        -RegisterButton_Click(Object sender, EventArgs e) Void
        -Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -AddField(Label label, TextBox textBox, String labelText, Int32 top, Int32 tabIndex) Void
        -SetupButton(Button button, String text, Boolean primary) Void
    }
    class BorrowerEditorForm {
        +BorrowerProfile Borrower
        -BorrowerProfile profile
        -IContainer components
        -Label titleLabel
        -Label accountLabel
        -Label nameLabel
        -TextBox nameBox
        -Label phoneLabel
        -TextBox phoneBox
        -Label emailLabel
        -TextBox emailBox
        -Label addressLabel
        -TextBox addressBox
        -Label idTypeLabel
        -ComboBox idTypeBox
        -Label idNumberLabel
        -TextBox idNumberBox
        -Button saveButton
        -Button cancelButton
        -SaveButton_Click(Object sender, EventArgs e) Void
        -Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
LoginForm --> UserService
BorrowerRegistrationForm --> UserService
BorrowerEditorForm --> BorrowerProfile
```

## UI · Program and related types

```mermaid
classDiagram
    class Program {
        -Main() Void
    }
    class ReportsForm {
        -UserAccount user
        -Label title
        -ComboBox report
        -ComboBox period
        -DateTimePicker date
        -Label rateLabel
        -NumericUpDown rate
        -Button refresh
        -Label label
        -TextBox search
        -Label hint
        -DataGridView grid
        -Label summary
        -RefreshReport(Object sender, EventArgs args) Void
        -Csv(Object value) String
        -Export(Object sender, EventArgs args) Void
        -Filter(Object sender, EventArgs args) Void
        -InitializeComponent() Void
    }
    class Theme {
        -Color Navy
        -Color Canvas
        -Color Ink
        -Color Muted
        -Color Accent
        -Color Danger
        -Font LabelFont
        -Button(String text, Boolean primary) Button
    }
    class MainForm {
        -UserService users
        -BorrowerService borrowers
        -UserAccount currentUser
        -LoanProductService products
        -LoanApplicationService applications
        -PaymentService payments
        -Dashboard snapshot
        -IContainer components
        -Panel sidebarPanel
        -Panel workspacePanel
        -Label brandLabel
        -Label brandCaptionLabel
        -Label userLabel
        -FlowLayoutPanel navigationPanel
        -Button dashboardButton
        -Button manageUsersButton
        -Button customersButton
        -Button loanProductsButton
        -Button applicationsButton
        -Button creditReviewButton
        -Button disbursementsButton
        -Button paymentsButton
        -Button collectionsButton
        -Button reportsButton
        -Button calculatorButton
        -Button settingsButton
        -Button borrowerApplyButton
        -Button borrowerLoansButton
        -Button borrowerHistoryButton
        -Button signOutButton
        -Label greetingLabel
        -Panel chartPanel
        -Label dashboardTitleLabel
        -Label dashboardSubtitleLabel
        -FlowLayoutPanel metricsPanel
        -Panel metricOnePanel
        -Panel metricTwoPanel
        -Panel metricThreePanel
        -Panel metricFourPanel
        -Label metricOneCaptionLabel
        -Label metricTwoCaptionLabel
        -Label metricThreeCaptionLabel
        -Label metricFourCaptionLabel
        -Label metricOneValueLabel
        -Label metricTwoValueLabel
        -Label metricThreeValueLabel
        -Label metricFourValueLabel
        -Label recentTitleLabel
        -DataGridView recentGrid
        -DataGridViewTextBoxColumn referenceColumn
        -DataGridViewTextBoxColumn customerColumn
        -DataGridViewTextBoxColumn typeColumn
        -DataGridViewTextBoxColumn statusColumn
        -DataGridViewTextBoxColumn updatedColumn
        -ConfigureForCurrentUser() Void
        -HasRole(String role) Boolean
        -DrawDashboard(Object sender, PaintEventArgs e) Void
        -DrawBars(Graphics graphics, Int32 left, Int32 width, String title, StringArray names, Int32Array counts, Brush brush) Void
        -RefreshDashboard() Void
        -ManageUsersButton_Click(Object sender, EventArgs e) Void
        -CustomersButton_Click(Object sender, EventArgs e) Void
        -ApplicationsButton_Click(Object sender, EventArgs e) Void
        -LoanProductsButton_Click(Object sender, EventArgs e) Void
        -CreditReviewButton_Click(Object sender, EventArgs e) Void
        -DisbursementsButton_Click(Object sender, EventArgs e) Void
        -PaymentsButton_Click(Object sender, EventArgs e) Void
        -CollectionsButton_Click(Object sender, EventArgs e) Void
        -ReportsButton_Click(Object sender, EventArgs e) Void
        -SettingsButton_Click(Object sender, EventArgs e) Void
        -BorrowerApplyButton_Click(Object sender, EventArgs e) Void
        -BorrowerLoansButton_Click(Object sender, EventArgs e) Void
        -BorrowerHistoryButton_Click(Object sender, EventArgs e) Void
        -CalculatorButton_Click(Object sender, EventArgs e) Void
        -OpenModule(String moduleName) Void
        -OpenModule(String moduleName, String borrowerName) Void
        -DashboardButton_Click(Object sender, EventArgs e) Void
        -SignOutButton_Click(Object sender, EventArgs e) Void
        -Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -ConfigureNavigationButton(Button button, String text, Int32 tabIndex, EventHandler click) Void
        -ConfigureMetricPanel(Panel panel, Label caption, Label value, String captionText, String valueText, Int32 index) Void
    }
ReportsForm --> UserAccount
MainForm --> UserService
MainForm --> BorrowerService
MainForm --> UserAccount
MainForm --> LoanProductService
MainForm --> LoanApplicationService
MainForm --> PaymentService
MainForm --> Dashboard
```

## UI · UserManagementForm and related types

```mermaid
classDiagram
    class UserManagementForm {
        -UserService users
        -IContainer components
        -Panel headerPanel
        -Panel toolbarPanel
        -Label titleLabel
        -Label subtitleLabel
        -TextBox searchBox
        -Button statusUserButton
        -Button deleteUserButton
        -Button addStaffButton
        -DataGridView grid
        -DataGridViewTextBoxColumn usernameColumn
        -DataGridViewTextBoxColumn displayNameColumn
        -DataGridViewTextBoxColumn roleColumn
        -DataGridViewCheckBoxColumn activeColumn
        -DataGridViewTextBoxColumn createdColumn
        -LoadUsers() Void
        -SelectedUser() UserAccount
        -SearchBox_TextChanged(Object sender, EventArgs e) Void
        -AddStaffButton_Click(Object sender, EventArgs e) Void
        -Grid_SelectionChanged(Object sender, EventArgs e) Void
        -UpdateStatusButton() Void
        -Toolbar_Resize(Object sender, EventArgs e) Void
        -StatusUserButton_Click(Object sender, EventArgs e) Void
        -DeleteUserButton_Click(Object sender, EventArgs e) Void
        -Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class UserEditorForm {
        +String Username
        +String DisplayName
        +String Role
        +String Password
        +Boolean IsActive
        -Boolean initialAdmin
        -Boolean requirePassword
        -IContainer components
        -Label headingLabel
        -Label usernameCaptionLabel
        -TextBox usernameBox
        -Label nameCaptionLabel
        -TextBox nameBox
        -Label roleCaptionLabel
        -ComboBox roleBox
        -Label passwordCaptionLabel
        -TextBox passwordBox
        -CheckBox showPasswordCheckBox
        -Label confirmCaptionLabel
        -TextBox confirmBox
        -CheckBox activeBox
        -Button cancelButton
        -Button saveButton
        -ConfigureEditor(UserAccount account) Void
        -SaveButton_Click(Object sender, EventArgs e) Void
        -ShowPasswordCheckBox_CheckedChanged(Object sender, EventArgs e) Void
        -Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class CustomerManagementForm {
        -BorrowerService borrowers
        -UserService users
        -IContainer components
        -Panel headerPanel
        -Panel toolbarPanel
        -Label titleLabel
        -Label subtitleLabel
        -TextBox searchBox
        -CheckBox includeArchivedCheckBox
        -Button addButton
        -Button editButton
        -Button archiveButton
        -DataGridView grid
        -DataGridViewTextBoxColumn nameColumn
        -DataGridViewTextBoxColumn phoneColumn
        -DataGridViewTextBoxColumn emailColumn
        -DataGridViewTextBoxColumn idTypeColumn
        -DataGridViewTextBoxColumn idNumberColumn
        -DataGridViewTextBoxColumn accountColumn
        -DataGridViewCheckBoxColumn archivedColumn
        -Label countLabel
        -SelectedBorrower() BorrowerProfile
        -LoadBorrowers() Void
        -Contains(String value, String query) Boolean
        -UpdateArchiveButton() Void
        -SearchBox_TextChanged(Object sender, EventArgs e) Void
        -IncludeArchived_CheckedChanged(Object sender, EventArgs e) Void
        -Grid_SelectionChanged(Object sender, EventArgs e) Void
        -AddButton_Click(Object sender, EventArgs e) Void
        -EditButton_Click(Object sender, EventArgs e) Void
        -ArchiveButton_Click(Object sender, EventArgs e) Void
        -Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
UserManagementForm --> UserService
CustomerManagementForm --> BorrowerService
CustomerManagementForm --> UserService
```

## UI · ModuleWorkspaceForm and related types

```mermaid
classDiagram
    class ModuleWorkspaceForm {
        -String moduleName
        -LoanApplicationService applications
        -BorrowerService borrowers
        -LoanProductService products
        -UserAccount currentUser
        -PaymentService payments
        -List~ObjectArray~ sampleRows
        -IContainer components
        -Label titleLabel
        -Label subtitleLabel
        -Label statusLabel
        -TextBox searchBox
        -ComboBox statusFilterBox
        -Button primaryButton
        -Button secondaryButton
        -Button tertiaryButton
        -DataGridView recordGrid
        -ConfigureModule() Void
        -LoadRows() Void
        -CreateSampleRows(String module) List~ObjectArray~
        -ApplyFilter() Void
        -SearchBox_TextChanged(Object sender, EventArgs e) Void
        -StatusFilterBox_SelectedIndexChanged(Object sender, EventArgs e) Void
        -PrimaryButton_Click(Object sender, EventArgs e) Void
        -SecondaryButton_Click(Object sender, EventArgs e) Void
        -TertiaryButton_Click(Object sender, EventArgs e) Void
        -Grid_CellDoubleClick(Object sender, DataGridViewCellEventArgs e) Void
        -GetSelectedBorrowerPayment() PaymentRecord
        -ShowSelectedPaymentReceipt() Void
        -PrintSelectedPaymentReceipt() Void
        -GetSelectedBorrowerApplication() LoanApplication
        -ShowBorrowerLoanDetails() Void
        -ShowBorrowerPaymentHistory() Void
        -ShowBorrowerTextDialog(String title, String content) Void
        -ShowPlaceholder(String action) Void
        -Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -ConfigureButton(Button b, String text, Int32 x, Int32 y, EventHandler click, Boolean primary) Void
    }
    class LoanApplicationWizardForm {
        -LoanApplicationService service
        -BorrowerService borrowers
        -LoanProductService products
        -UserAccount currentUser
        -IContainer components
        -TableLayoutPanel layoutPanel
        -FlowLayoutPanel buttonPanel
        -TabControl steps
        -ComboBox borrowerBox
        -ComboBox productBox
        -ComboBox termBox
        -TextBox amountBox
        -TextBox purposeBox
        -TextBox coMakerBox
        -TextBox collateralBox
        -DateTimePicker releaseDatePicker
        -Label summaryLabel
        -Label documentsHeaderLabel
        -Label documentsNoteLabel
        -CheckedComboBox documentsProvidedCombo
        -Button backButton
        -Button nextButton
        -Button submitButton
        -Button cancelButton
        -ConfigureProducts() Void
        -Product_Changed(Object sender, EventArgs e) Void
        -ConfigureBorrower() Void
        -Back_Click(Object sender, EventArgs e) Void
        -Next_Click(Object sender, EventArgs e) Void
        -UpdateButtons() Void
        -RefreshSummary() Void
        -Submit_Click(Object sender, EventArgs e) Void
        -Steps_SelectedIndexChanged(Object sender, EventArgs e) Void
        -Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -AddLabel(Control parent, String text, Int32 x, Int32 y) Void
        -SetupCombo(Control parent, ComboBox combo, Int32 x, Int32 y, Int32 width, StringArray values) Void
        -SetupText(Control parent, TextBox textBox, Int32 x, Int32 y, Int32 width, String value, Boolean stretch) Void
        -SetupButton(Button button, String text, Boolean primary) Void
    }
ModuleWorkspaceForm --> LoanApplicationService
ModuleWorkspaceForm --> BorrowerService
ModuleWorkspaceForm --> LoanProductService
ModuleWorkspaceForm --> UserAccount
ModuleWorkspaceForm --> PaymentService
LoanApplicationWizardForm --> LoanApplicationService
LoanApplicationWizardForm --> BorrowerService
LoanApplicationWizardForm --> LoanProductService
LoanApplicationWizardForm --> UserAccount
LoanApplicationWizardForm --> CheckedComboBox
```

## UI · LoanApplicationManagementForm and related types

```mermaid
classDiagram
    class LoanApplicationManagementForm {
        -LoanApplicationService service
        -BorrowerService borrowers
        -LoanProductService products
        -UserAccount currentUser
        -CheckBox mine
        -IContainer components
        -DataGridView applicationGrid
        -TextBox searchBox
        -TextBox notesBox
        -ComboBox statusBox
        -Label countLabel
        -Button newButton
        -Button reviewButton
        -Button documentsButton
        -Button historyButton
        -Button assessmentButton
        -ConfigureAssignments() Void
        -LoadApplications() Void
        -New_Click(Object sender, EventArgs e) Void
        -Review_Click(Object sender, EventArgs e) Void
        -Assessment_Click(Object sender, EventArgs e) Void
        -SelectedApplicationId() String
        -Documents_Click(Object sender, EventArgs e) Void
        -RefreshDocumentList(String id, IList~String~ documents, ListBox list) Void
        -SaveDocumentReview(String id, String document, Boolean verified, Form dialog, IList~String~ documents, ListBox list) Void
        -History_Click(Object sender, EventArgs e) Void
        -Search_TextChanged(Object sender, EventArgs e) Void
        -Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class LoanProductManagementForm {
        -LoanProductService service
        -TextBox filter
        -IContainer components
        -TableLayoutPanel layoutPanel
        -Panel headerPanel
        -FlowLayoutPanel footerPanel
        -Label titleLabel
        -Label subtitleLabel
        -Label countLabel
        -DataGridView productGrid
        -Button newButton
        -Button editButton
        -CreateDefaultService() LoanProductService
        -LoadProducts() Void
        -SelectedProduct() LoanProduct
        -New_Click(Object sender, EventArgs e) Void
        -Edit_Click(Object sender, EventArgs e) Void
        -Grid_SelectionChanged(Object sender, EventArgs e) Void
        -Grid_CellDoubleClick(Object sender, DataGridViewCellEventArgs e) Void
        -UpdateEditButton() Void
        -Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class LoanProductEditorForm {
        +LoanProduct Product
        -LoanProductService service
        -LoanProduct originalProduct
        -IContainer components
        -TableLayoutPanel layoutPanel
        -TableLayoutPanel contentPanel
        -TableLayoutPanel fieldsPanel
        -Panel scrollPanel
        -FlowLayoutPanel buttonPanel
        -Label titleLabel
        -Label nameLabel
        -Label interestTypeLabel
        -Label rateLabel
        -Label feeLabel
        -Label minLabel
        -Label maxLabel
        -Label termsLabel
        -Label docsLabel
        -Label collateralLabel
        -Label graceLabel
        -Label penaltyLabel
        -TextBox nameBox
        -TextBox rateBox
        -TextBox feeBox
        -TextBox minBox
        -TextBox maxBox
        -TextBox docsBox
        -TextBox graceBox
        -TextBox penaltyBox
        -ComboBox interestTypeBox
        -CheckedListBox termsBox
        -CheckBox collateralBox
        -CheckBox activeBox
        -Button saveButton
        -Button cancelButton
        -ComboBox methodBox
        -PopulateFields(LoanProduct product) Void
        -Save_Click(Object sender, EventArgs e) Void
        -Parse(TextBox box, String label) Decimal
        -Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -AddRow(Control label, Control input, Int32 height) Void
        -SetupLabel(Label label, String text) Void
        -SetupText(TextBox textBox) Void
        -SetupButton(Button button, String text, Boolean primary) Void
    }
LoanApplicationManagementForm --> LoanApplicationService
LoanApplicationManagementForm --> BorrowerService
LoanApplicationManagementForm --> LoanProductService
LoanApplicationManagementForm --> UserAccount
LoanProductManagementForm --> LoanProductService
LoanProductEditorForm --> LoanProductService
LoanProductEditorForm --> LoanProduct
```

## UI · CheckedComboBox and related types

```mermaid
classDiagram
    class CheckedComboBox {
        -TextBox displayBox
        -Button dropButton
        -CheckedListBox checkedList
        -ToolStripControlHost listHost
        -ToolStripDropDown dropDown
        -Dispose(Boolean disposing) Void
        +SetItems(IEnumerable~String~ items, IEnumerable~String~ checkedItems) Void
        +GetCheckedItems() IList~String~
        -OnResize(EventArgs e) Void
        -ResizeDropDown() Void
        -ToggleDropDown(Object sender, EventArgs e) Void
        -CheckedList_ItemCheck(Object sender, ItemCheckEventArgs e) Void
        -RefreshDisplay() Void
    }
    class PaymentEntryForm {
        -PaymentService payments
        -LoanApplicationService applications
        -UserAccount currentUser
        -List~LoanApplication~ activeLoans
        -Boolean changingPaymentOptions
        -IContainer components
        -TextBox amountBox
        -TextBox receiptText
        -ComboBox customerBox
        -ComboBox loanBox
        -ComboBox methodBox
        -Button previewButton
        -Button processButton
        -Button printReceiptButton
        -Label balanceLabel
        -DateTimePicker paymentDatePicker
        -CheckBox advanceCheck
        -CheckBox settlementCheck
        -LoadActiveLoans() Void
        -SelectedLoan() LoanApplication
        -Loan_SelectedIndexChanged(Object sender, EventArgs e) Void
        -TryGetPayment(Decimal& amount, LoanApplication& loan) Boolean
        -Preview_Click(Object sender, EventArgs e) Void
        -Process_Click(Object sender, EventArgs e) Void
        -Advance_CheckedChanged(Object sender, EventArgs e) Void
        -Settlement_CheckedChanged(Object sender, EventArgs e) Void
        -PrintReceipt_Click(Object sender, EventArgs e) Void
        -Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -AddLabel(Control p, String t, Int32 x, Int32 y) Void
        -SetupCombo(ComboBox b, Control p, Int32 x, Int32 y, Int32 w, String first, StringArray rest) Void
        -SetupText(TextBox b, Control p, Int32 x, Int32 y, Int32 w, String value) Void
        -SetupButton(Button b, String t, Int32 x, Int32 y, Boolean primary) Void
    }
    class LoanCalculatorForm {
        -LoanProductService products
        -IContainer components
        -ComboBox productBox
        -ComboBox termBox
        -TextBox amountBox
        -Label resultLabel
        -DataGridView scheduleGrid
        -Button calculateButton
        -Product_Changed(Object sender, EventArgs e) Void
        -Calculate_Click(Object sender, EventArgs e) Void
        -Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -AddLabel(String text, Int32 x, Int32 y) Void
    }
    class LoanDisbursementForm {
        -LoanApplicationService service
        -UserAccount currentUser
        -DataGridView grid
        -Label message
        -Button prepareButton
        -Button printButton
        -Button recordButton
        -LoanDisbursement prepared
        -TextBox search
        -InitializeComponent() Void
        -ConfigureButton(Button button, String text, Boolean primary) Void
        -LoadRows() Void
        -SelectedApplicationId() String
        -SelectionChanged(Object sender, EventArgs e) Void
        -Prepare_Click(Object sender, EventArgs e) Void
        -SelectedDisbursement() LoanDisbursement
        -Print_Click(Object sender, EventArgs e) Void
        -BuildContract(LoanDisbursement d) String
        -Record_Click(Object sender, EventArgs e) Void
    }
PaymentEntryForm --> PaymentService
PaymentEntryForm --> LoanApplicationService
PaymentEntryForm --> UserAccount
LoanCalculatorForm --> LoanProductService
LoanDisbursementForm --> LoanApplicationService
LoanDisbursementForm --> UserAccount
LoanDisbursementForm --> LoanDisbursement
```

## UI · LoanCollectionManagementForm and related types

```mermaid
classDiagram
    class LoanCollectionManagementForm {
        -LoanApplicationService applications
        -PaymentService payments
        -UserAccount currentUser
        -DataGridView loansGrid
        -DataGridView scheduleGrid
        -TextBox searchBox
        -ComboBox scheduleFilter
        -Label summaryLabel
        -InitializeComponent() Void
        -ConfigureGrid(DataGridView grid) Void
        -AddGridColumn(DataGridView grid, String name, String title, Single fillWeight, Int32 minimumWidth, Boolean hidden) Void
        -MakeButton(String text, Boolean primary) Button
        -LoadLoans() Void
        -SelectedLoan() LoanApplication
        -LoanSelectionChanged(Object sender, EventArgs e) Void
        -LoadSelectedSchedule() Void
        -ApplyLoanSearch() Void
        -SearchChanged(Object sender, EventArgs e) Void
        -ScheduleFilterChanged(Object sender, EventArgs e) Void
        -EnterPayment_Click(Object sender, EventArgs e) Void
    }
    class StaffDialogs {
        -Money(Decimal value) NumericUpDown
        -Show(Form owner, String title, Action~Action`2~ build, Action save) Void
        +Settings(Form owner, UserAccount actor) Void
        +Details(Form owner, UserAccount user, BorrowerProfile profile) Void
    }
    class LoginForm_DesignUserRepository {
        +LoadAll() IList~UserAccount~
        +SaveAll(IList~UserAccount~ accounts) Void
    }
    class MainForm_DesignUserRepository {
        +LoadAll() IList~UserAccount~
        +SaveAll(IList~UserAccount~ accounts) Void
    }
    class UserManagementForm_DesignUserRepository {
        +LoadAll() IList~UserAccount~
        +SaveAll(IList~UserAccount~ accounts) Void
    }
    class CustomerManagementForm_DesignBorrowerRepository {
        +LoadAll() IList~BorrowerProfile~
        +SaveAll(IList~BorrowerProfile~ profiles) Void
    }
LoanCollectionManagementForm --> LoanApplicationService
LoanCollectionManagementForm --> PaymentService
LoanCollectionManagementForm --> UserAccount
IUserRepository <|.. LoginForm_DesignUserRepository
IUserRepository <|.. MainForm_DesignUserRepository
IUserRepository <|.. UserManagementForm_DesignUserRepository
IBorrowerRepository <|.. CustomerManagementForm_DesignBorrowerRepository
```

## UI · CustomerManagementForm_DesignUserRepository and related types

```mermaid
classDiagram
    class CustomerManagementForm_DesignUserRepository {
        +LoadAll() IList~UserAccount~
        +SaveAll(IList~UserAccount~ accounts) Void
    }
    class LoanApplicationWizardForm_BorrowerChoice {
        +BorrowerProfile Profile
        +ToString() String
    }
    class LoanProductManagementForm_DesignProductRepository {
        -IList~LoanProduct~ items
        +LoadAll() IList~LoanProduct~
        +SaveAll(IList~LoanProduct~ products) Void
    }
    class LoanProductEditorForm_TermOption {
        +Int32 Months
        +ToString() String
    }
IUserRepository <|.. CustomerManagementForm_DesignUserRepository
LoanApplicationWizardForm_BorrowerChoice --> BorrowerProfile
ILoanProductRepository <|.. LoanProductManagementForm_DesignProductRepository
```

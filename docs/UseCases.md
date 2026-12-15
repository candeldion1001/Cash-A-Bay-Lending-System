# Cash-A-Bay use cases

The four actors share a login form. Each session opens a role-specific dashboard. Signing out returns to login. The diagram shows permitted paths in the desktop interface.

```mermaid
flowchart LR
    A[Admin]
    O[Loan officer]
    C[Cashier]
    B[Borrower]
    subgraph Cash-A-Bay
        users([Create staff and manage account status])
        settings([Configure limit and inspect audit log])
        assign([Assign an officer])
        mine([Monitor assigned loans])
        profile([Maintain borrower information and guarantors])
        classify([Classify or blacklist a borrower])
        product([Set product rules and calculation method])
        apply([Submit application])
        review([Verify documents and assess credit])
        recommend([Recommend above-limit loan])
        approve([Decide within authority])
        override([Reopen final decision with reason])
        release([Prepare contract and release funds])
        collect([Record payment and print receipt])
        overdue([Review outstanding installments])
        defer([Defer overdue schedule])
        reports([Filter and export permitted reports])
        own([View own status and payment history])
        register([Register for approval])
    end
    A --> users & settings & assign & classify & product & override & defer
    A --> profile & apply & review & approve & release & collect & overdue & reports
    O --> mine & profile & apply & review & recommend & approve & overdue & reports
    C --> release & collect & overdue & reports
    B --> register & apply & own
```

## Handoffs

1. Admin activates a registered borrower. A borrower submits a request or staff selects an existing customer.
2. An officer or admin reviews the application. Above the configured limit, an officer recommends and an admin makes the final decision. Conditions must be confirmed before release.
3. A cashier or admin checks the approved request, prepares the contract and releases the loan. The application becomes Active. Scheduled installments become visible in Collections.
4. A cashier or admin posts a receipt. The borrower sees payment history for their account. Full settlement changes the loan to Paid.
5. Admin may defer unpaid dates on an overdue loan. The system retains a reason and history entry.

## Report visibility

| Role | Available views |
|---|---|
| Admin | All loan, payment, financial and customer reports |
| Loan Officer | Active, released, aging, matured and pre-terminated loans, overdue accounts, top borrowers, blacklist and payment behavior |
| Cashier | Daily collections, customer payment history, expected versus actual, overdue accounts and releases |
| Borrower | Own application and payment screens only |

The officer assignment checkbox filters a shared staff queue. It does not isolate each officer’s records. The paper calls for monitoring assigned loans but does not specify exclusive ownership.

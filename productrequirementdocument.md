# SmartMoney -- Product Requirements Document

**Project type:** MSSA CAD mini-project\
**Current platform:** C# Console Application\
**Status:** Expense tracking and budget management implemented and
tested

## 1. Product overview

SmartMoney is a personal finance helper intended to help users record
income and expenses, monitor spending against monthly budgets, and learn
about investment concepts. The initial release is a console application
built with C# and Spectre.Console. Business logic is separated into a
.NET class library to support a future .NET MAUI interface.

## 2. Problem statement

People may find it difficult to keep track of where their money comes
from, where it goes, and whether their spending is within a monthly
limit. SmartMoney provides a simple place to record transactions and
compare categorized spending with budgets.

## 3. Goals

-   Record income and expense transactions.
-   Calculate total income, total expenses, and balance.
-   Allow users to create monthly category budgets.
-   Show spending, remaining budget, and budget usage.
-   Demonstrate C# object-oriented programming and maintainable project
    structure.
-   Establish reusable business logic for a future graphical
    application.

## 4. Target users

Individuals who want a simple, introductory tool for tracking personal
income, expenses, and monthly category budgets.

## 5. Functional requirements

### FR-1: Add income --- Implemented

The user can enter an income amount, description, and source. The
application records the transaction with an ID and date.

### FR-2: Add expense --- Implemented

The user can enter an expense amount, description, and category. The
application records the transaction with an ID and date.

### FR-3: View dashboard --- Implemented

The application displays total income, total expenses, and the
calculated balance.

### FR-4: View transaction history --- Implemented

The application displays recorded income and expense transactions.

### FR-5: Create monthly budget --- Implemented

The user can create a monthly spending limit for an expense category.
The system validates the budget amount and prevents a second budget for
the same category, month, and year.

### FR-6: View budget summary --- Implemented

The application calculates spending for each budget's category and
month, then displays the budget limit, spent amount, remaining amount,
usage percentage, and status.

### FR-7: Investment education --- Planned / in progress

The application is intended to provide general educational information
about investment types, potential benefits, and risks. This feature
should not be presented as personalized investment advice.

### FR-8: Investment calculator --- Planned

The application is intended to include an educational calculator for
illustrating investment growth assumptions. Calculated results will be
estimates, not guarantees.

### FR-9: Receipt scanning --- Future enhancement

The application may use Azure AI Document Intelligence to extract
information from receipts through a backend API.

### FR-10: Graphical application --- Future enhancement

A .NET MAUI interface is planned to reuse the business logic in
`SmartMoney.Core`.

## 6. Non-functional requirements

-   **Maintainability:** Keep models, services, and user-interface code
    separated.
-   **Reusability:** Keep core business logic independent of the console
    interface.
-   **Validation:** Reject invalid transaction and budget values.
-   **Usability:** Provide clear prompts, menus, and readable summaries.
-   **Extensibility:** Allow additional features and a future UI to be
    added without rewriting the core business logic.

## 7. Data and model design

  -----------------------------------------------------------------------
  Model                               Responsibility
  ----------------------------------- -----------------------------------
  `Transaction`                       Abstract base model for shared
                                      transaction data and behavior

  `IncomeTransaction`                 Represents income and stores its
                                      source

  `ExpenseTransaction`                Represents an expense and stores
                                      its category

  `Budget`                            Represents a category spending
                                      limit for a month and year
  -----------------------------------------------------------------------

`ExpenseCategory` defines the available expense categories.
`ExpenseTracker` manages transactions and calculations. `BudgetManager`
manages budgets and calculates spending against them.

## 8. Technical design

-   `SmartMoney.Core` contains models, enums, and business services.
-   `SmartMoney.Console` contains the Spectre.Console user interface.
-   The console project references the Core class library.
-   The current implementation uses in-memory collections (`List<T>`);
    information is not persisted after the application closes.

## 9. Scope and exclusions

### In scope for the current implementation

-   Console-based income and expense entry.
-   Dashboard calculations.
-   Transaction history.
-   Monthly category budgets and budget status.

### Not currently implemented

-   Database or file persistence.
-   User registration and authentication.
-   Multi-user support or cloud synchronization.
-   Investment recommendations or brokerage transactions.
-   Receipt image upload and AI extraction.
-   .NET MAUI user interface.

## 10. Acceptance criteria

The current implementation is considered to meet its core requirements
when:

1.  A user can add income and expenses with valid details.
2.  Dashboard totals correctly reflect the recorded transactions.
3.  Transaction history displays the transactions entered during the
    current run.
4.  A user can create a monthly budget for an expense category.
5.  A duplicate budget for the same category and month is rejected.
6.  Budget spending and remaining amounts reflect matching expenses for
    that month and year.
7.  Budget usage and status are displayed in the budget summary.

## 11. Risks and limitations

-   In-memory storage means data is lost when the application closes.
-   Budget calculations depend on transaction dates and the selected
    budget month/year.
-   Investment information must be presented as general education and
    should communicate uncertainty and risk.
-   Receipt scanning will require secure backend handling of credentials
    and uploaded receipt data.

## 12. Future roadmap

1.  Finish and integrate investment education.
2.  Implement an investment calculator.
3.  Add persistent data storage.
4.  Add receipt scanning through a backend API and Azure AI Document
    Intelligence.
5.  Develop a .NET MAUI interface using the existing Core project.

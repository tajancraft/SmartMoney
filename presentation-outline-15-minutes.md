# SmartMoney -- 15-Minute Project Presentation

## 1. Introduction

"SmartMoney is a personal finance helper that I am developing in C# for
my MSSA CAD mini-project. The goal is to help users track income and
expenses and manage monthly spending budgets. I started with a console
application so I could focus on the C# business logic and
object-oriented programming: encapsulation, abstraction, inheritance, and polymorphism. 
I used Spectre.Console to make the terminal interface more interactive and readable."

## 2. Architecture and model classes

Two main sections

-   `SmartMoney.Core` contains reusable models, enums, and services.
-   `SmartMoney.Console` contains the user interface.
-   The Console project references Core.

Main models

-   `Transaction`: abstract base class with shared transaction
    information.
-   `IncomeTransaction`: an income transaction with a source.
-   `ExpenseTransaction`: an expense transaction with a category.
-   `Budget`: a monthly spending limit for one category.

Separating the Core library from the console UI will make
it easier to reuse the business logic in a future .NET MAUI application.

## 3. Methods and business logic

### ExpenseTracker

-   `AddIncome()` creates and stores an income transaction.
-   `AddExpense()` creates and stores an expense transaction.
-   `GetTotalIncome()` calculates income.
-   `GetTotalExpenses()` calculates expenses.
-   `GetBalance()` adds each transaction's balance impact.

### BudgetManager

-   `AddBudget()` creates a budget and checks for duplicates.
-   `GetSpentAmount()` totals expenses matching the budget category and
    month/year.
-   `GetRemainingAmount()` subtracts spending from the budget limit.
-   `GetUsagePercentage()` calculates the percentage used.
-   `IsOverBudget()` checks whether spending exceeds the limit.

## 4. Live demonstration

## 5. Object-oriented programming concepts

### Encapsulation

Properties use `private set` so other classes cannot directly change
important values after construction. Constructors validate input and
initialize objects.

### Inheritance

`IncomeTransaction` and `ExpenseTransaction` inherit from the abstract
`Transaction` class. This avoids duplicating shared properties such as
ID, date, amount, and description.

### Polymorphism

`Transaction` declares `GetBalanceImpact()`. Income overrides it to
return a positive amount, and expense overrides it to return a negative
amount. The tracker can store both types in one `List<Transaction>` and
call the correct implementation.

### Abstraction

`Transaction` is abstract. It defines common transaction structure and
behavior while requiring derived classes to provide their own
balance-impact implementation.

## 6. Planned features and why they are not yet implemented

-   **Investment education:** planned to provide general descriptions of
    investment types, risks, and potential benefits.
-   **Investment calculator:** planned as an educational tool for
    illustrating possible growth over time.
-   **Receipt scanning:** planned to explore Azure AI Document
    Intelligence. A backend API will be needed to protect credentials
    and handle receipt processing securely.
-   **.NET MAUI:** planned as a graphical interface that reuses the Core
    business logic.

The first priority was to establish and test the core transaction and budget functionality
before adding more complex features and integrations.

## 7. Limitations and what I would do differently

**Current limitation:** Transactions and budgets are stored in memory.
When the application closes, the data is lost.

**What I would do differently next time:**

-   Use a database or another storage option.
-   Add automated unit tests for calculations, validation, and
    duplicate-budget handling.
-   Improve date selection so users can manage budgets for different
    months.
-   Add clearer separation between input validation and user-interface
    code as the project grows.

## 8. Conclusion

"SmartMoney currently demonstrates how I can use C# object-oriented
programming to build a working application. I implemented income and
expense tracking, dashboard calculations, transaction history, and
monthly budget monitoring. I also separated the business logic from the
user interface so the project can grow into a MAUI application. My next
steps are investment education, an investment calculator, persistent
storage, and receipt scanning."

## Questions to prepare for

**Why did you use an abstract Transaction class?**\
Income and expenses share common data and behavior. The abstract base
class provides a common structure while requiring each transaction type
to define its own balance impact.

**Why use a separate Core class library?**\
It keeps business logic independent from the console UI and makes that
logic reusable by a future MAUI application.

**Why is data lost when the application closes?**\
The current version uses in-memory lists. Database or file persistence
is a future enhancement.

**How do you calculate the balance?**\
Income returns a positive balance impact and expenses return a negative
balance impact. The tracker sums those impacts.

**How do you calculate budget usage?**\
The application divides matching expenses by the monthly budget limit
and multiplies by 100.

**What was the most important design decision?**\
Separating models and business services from the console interface. This
makes the project easier to maintain and extend.

# SmartMoney -- Personal Finance Helper

## Overview

SmartMoney is a C# personal finance helper built as an MSSA Cloud
Application Development mini-project. Its goal is to help users
understand their day-to-day finances by recording income and expenses,
tracking a monthly spending budget, and eventually exploring basic
investment concepts.

The current implementation is a **C# Console Application** using
**Spectre.Console** for an interactive terminal interface. Business
models and services are organized in a separate class library so that
the logic can be reused by a future .NET MAUI application.

## Current status

### Implemented and tested

-   Console application setup with Spectre.Console.
-   Income and expense transaction models.
-   Expense categories.
-   Expense tracking service.
-   Dashboard totals for income, expenses, and balance.
-   Transaction history display.
-   Monthly budget model and budget-management service.
-   Budget creation and duplicate-category/month validation.
-   Budget summary showing spending, remaining amount, usage percentage,
    and status.

### Planned or in progress

-   Investment education library and interactive investment menu.
-   Investment calculator.
-   Persistent data storage. Current data is held in memory and is lost
    when the application closes.
-   Receipt scanning using Azure AI Document Intelligence through a
    secure backend API.
-   .NET MAUI user interface that reuses the Core project.

## Technology stack

  Technology           Purpose
  -------------------- ---------------------------------------------
  C#                   Application language
  .NET                 Application platform and runtime
  Visual Studio 2026   Development environment
  Spectre.Console      Console menus, prompts, tables, and styling
  .NET Class Library   Reusable models and business logic
  .NET Console App     Initial user interface

## Solution structure

``` text
SmartMoney/
├── SmartMoney.Core/
│   ├── Enums/
│   │   └── ExpenseCategory.cs
│   ├── Models/
│   │   ├── Transaction.cs
│   │   ├── IncomeTransaction.cs
│   │   ├── ExpenseTransaction.cs
│   │   └── Budget.cs
│   └── Services/
│       ├── ExpenseTracker.cs
│       └── BudgetManager.cs
│
└── SmartMoney.Console/
    └── Program.cs
```

The structure may expand as additional features are implemented.

## Core features

### 1. Income and expense tracking

Users can add income and expenses. Each transaction stores an ID, date,
amount, and description. Income transactions also store an income
source; expense transactions store an expense category.

The dashboard calculates:

-   Total income
-   Total expenses
-   Current balance

The transaction history displays the recorded transactions.

### 2. Monthly budget management

Users can create a monthly spending limit for an expense category. The
application calculates the amount spent in that category during the
budget month and year.

The budget summary displays:

-   Category
-   Monthly budget limit
-   Amount spent
-   Remaining amount
-   Percentage of budget used
-   Status: On Track, Near Limit, or Over Budget

The current implementation allows one budget per category for a given
month and year.

## Object-oriented programming concepts

### Encapsulation

Transaction and budget properties use private setters. This prevents
other classes from changing those values directly after an object is
created. Constructors and methods control how objects are initialized
and updated.

### Inheritance

`IncomeTransaction` and `ExpenseTransaction` inherit from the abstract
`Transaction` base class. They share common transaction information
while retaining their own specialized properties.

### Polymorphism

The base `Transaction` class defines the abstract `GetBalanceImpact()`
method. `IncomeTransaction` returns a positive amount, while
`ExpenseTransaction` returns a negative amount. The expense tracker can
process both through a `List<Transaction>` and call the appropriate
implementation.

### Abstraction

`Transaction` is abstract. It defines the common structure and required
behavior for transaction types without being instantiated directly.

## Important implementation details

-   `ExpenseTracker` owns the transaction collection and provides
    methods to add income, add expenses, and calculate totals.
-   `BudgetManager` owns the budget collection and uses an
    `ExpenseTracker` instance to calculate spending.
-   The console UI calls service methods rather than implementing
    financial calculations directly.
-   Data is currently stored in in-memory `List<T>` collections. No
    database or file persistence has been implemented.

## Running the project

1.  Open the `SmartMoney` solution in Visual Studio.
2.  Confirm that `SmartMoney.Console` references `SmartMoney.Core`.
3.  Confirm that the `Spectre.Console` NuGet package is installed in
    `SmartMoney.Console`.
4.  Set `SmartMoney.Console` as the startup project.
5.  Build the solution and run the console application.

## Known limitations

-   Data is lost when the application closes because storage is in
    memory.
-   The application is an educational project, not a financial
    institution or investment advisory service.
-   Budget calculations use the transaction dates and the budget's month
    and year.
-   No user accounts, authentication, cloud synchronization, or database
    are currently implemented.

## Future development

1.  Complete the investment education module.
2.  Add an investment calculator for educational scenarios.
3.  Add persistent storage.
4.  Build a backend API for receipt processing with Azure AI Document
    Intelligence.
5.  Build a .NET MAUI interface that reuses `SmartMoney.Core`.
6.  Bank API integration: Authorized, read-only access to 
    account balances and transaction history.
7.  Security: OAuth where supported, Azure Key Vault for 
    secrets, HTTPS, user consent, and protection of financial information.


## Project purpose

SmartMoney demonstrates foundational C# and .NET development skills,
including object-oriented design, collections, LINQ, validation,
separation of concerns, and an interactive console user interface.

using SmartMoney.Core.Enums;
using SmartMoney.Core.Models;
using SmartMoney.Core.Services;
using Spectre.Console;

ExpenseTracker Tracker = new();
BudgetManager BudgetManager = new BudgetManager(Tracker);
InvestmentLibrary InvestmentCatalog = new InvestmentLibrary();

// Clear the console
AnsiConsole.Clear();

// Display application title
AnsiConsole.Write(
    new FigletText("SmartMoney")
        .Centered()
        .Color(Color.Green)
);

// Main application menu
while (true)
{
    // Display subtitle
    AnsiConsole.Write(new Rule("[grey]PERSONAL FINANCE HELPER[/]"));

    string menuChoice = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("\n[green]Select an option:[/]")
            .HighlightStyle(new Style(Color.Green))
            .AddChoices(
                "View Dashboard",
                "Add Income",
                "Add Expense",
                "Transaction History",
                "Budget Management",
                "Investment Options",
                "Exit"
            )
    );

    switch (menuChoice)
    {
        case "View Dashboard":
            ShowDashboard();
            break;

        case "Add Income":
            AddIncome();
            break;

        case "Add Expense":
            AddExpense();
            break;

        case "Transaction History":
            ShowTransactions();
            break;

        case "Budget Management":
            ManageBudgets();
            break;

        case "Investment Options":
            ShowInvestmentEducation();
            break;

        case "Exit":
            AnsiConsole.MarkupLine("\n[green]Thank you for using SmartMoney![/]");
            return;
    }
    AnsiConsole.MarkupLine("\n[grey]Press Enter to return to the menu...[/]");

    Console.ReadLine();
    AnsiConsole.Clear();

}
void ShowDashboard()
{
    AnsiConsole.Write(new Rule("[green]FINANCIAL SUMMARY[/]"));

    Table table = new Table();

    table.AddColumn("Financial Item");
    table.AddColumn("Amount");

    table.AddRow(
        "Total Income",
        $"[green]{Tracker.GetTotalIncome():C}[/]"
    );

    table.AddRow(
        "Total Expenses",
        $"[red]{Tracker.GetTotalExpenses():C}[/]"
    );

    table.AddRow(
        "[bold]Current Balance[/]",
        $"[bold]{Tracker.GetBalance():C}[/]"
    );

    AnsiConsole.Write(table);
}

void AddIncome()
{
    AnsiConsole.Write(new Rule("[green]ADD INCOME[/]"));

    /*
    Console.WriteLine("Enter income amount");
    decimal amount = decimal.Parse(Console.ReadLine());
    if (amount < 0)
        ArgumentOutOfRangeException.ThrowIfNegative(amount);
    */

    decimal amount = AnsiConsole.Prompt(
        new TextPrompt<decimal>("Enter income amount:")
            .Validate(
                value => value > 0, 
                "[red]Income must be greater than zero.[/]"
            )
    );

    string description = AnsiConsole.Prompt(
        new TextPrompt<string>("Enter description:")
            .Validate(
                value => !string.IsNullOrWhiteSpace(value),
                "[red]Description is required.[/]"
            )
    );

    string source = AnsiConsole.Prompt(
        new TextPrompt<string>("Enter income source:")
            .Validate(
                value => !string.IsNullOrWhiteSpace(value),
                "[red]Income source is required.[/]"
            )
    );

    Tracker.AddIncome(amount, description, source);

    AnsiConsole.MarkupLine(
        "\n[green]Income successfully added![/]"
    );
}

void AddExpense()
{
    AnsiConsole.Write(new Rule("[red]ADD EXPENSE[/]"));

    decimal amount = AnsiConsole.Prompt(
        new TextPrompt<decimal>("Enter expense amount:")
            .Validate(
                value => value > 0,
                "[red]Amount must be greater than zero.[/]"
            )
    );

    string description = AnsiConsole.Prompt(
        new TextPrompt<string>("Enter description:")
            .Validate(
                value => !string.IsNullOrWhiteSpace(value),
                "[red]Description is required.[/]"
            )
    );

    ExpenseCategory category = AnsiConsole.Prompt(
        new SelectionPrompt<ExpenseCategory>()
            .Title("Select expense category:")
            .AddChoices(
                Enum.GetValues<ExpenseCategory>()
            )
    );

    Tracker.AddExpense(amount, description, category);

    AnsiConsole.MarkupLine(
        "\n[green]Expense successfully added![/]"
    );
}

void ShowTransactions()
{
    AnsiConsole.Write(new Rule("[green]TRANSACTION HISTORY[/]"));

    var transactions = Tracker.GetTransactions();

    if (transactions.Count == 0)
    {
        AnsiConsole.MarkupLine("[yellow]No transactions found.[/]");
        return;
    }

    Table table = new Table();

    table.AddColumn("ID");
    table.AddColumn("Date");
    table.AddColumn("Type");
    table.AddColumn("Description");
    table.AddColumn("Amount");

    foreach (Transaction transaction in transactions)
    {
        table.AddRow(
            transaction.Id.ToString(),
            transaction.Date.ToString("d"),
            transaction.TransactionType,
            Markup.Escape(transaction.Description),
            transaction.Amount.ToString("C")
        );
    }

    AnsiConsole.Write(table);
}

void ManageBudgets()
{
    while (true)
    {
        AnsiConsole.Clear();

        AnsiConsole.Write(
            new FigletText("Budgets")
                .Centered()
                .Color(Color.Green)
        );

        string choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[green]Budget Management[/]")
                .AddChoices(
                    "Create Budget",
                    "View Budgets",
                    "Return to Main Menu"
                )
        );

        switch (choice)
        {
            case "Create Budget":
                CreateBudget();
                break;

            case "View Budgets":
                ShowBudgets();
                break;

            case "Return to Main Menu":
                return;
        }

        AnsiConsole.MarkupLine(
            "\n[grey]Press Enter to continue...[/]"
        );

        Console.ReadLine();
    }

    void CreateBudget()
    {
        AnsiConsole.Clear();

        AnsiConsole.Write(
            new Rule("[green]CREATE MONTHLY BUDGET[/]")
        );

        ExpenseCategory category = AnsiConsole.Prompt(
            new SelectionPrompt<ExpenseCategory>()
                .Title("Select expense category:")
                .AddChoices(Enum.GetValues<ExpenseCategory>())
        );

        decimal limit = AnsiConsole.Prompt(
            new TextPrompt<decimal>("Enter monthly spending limit:")
                .ValidationErrorMessage("[red]Enter a valid number.[/]")
                .Validate(
                    value => value > 0,
                    "[red]Budget must be greater than zero.[/]"
                )
        );

        DateTime today = DateTime.Today;

        bool success = BudgetManager.AddBudget(
            category,
            limit,
            today.Month,
            today.Year
        );

        if (success)
        {
            AnsiConsole.MarkupLine("\n[green]Budget successfully created![/]");
        }
        else
        {
            AnsiConsole.MarkupLine(
                "\n[yellow]A budget for this category already exists this month.[/]"
            );
        }
    }

    void ShowBudgets()
    {
        AnsiConsole.Clear();

        AnsiConsole.Write(
            new Rule("[green]MONTHLY BUDGET SUMMARY[/]")
        );

        var budgets = BudgetManager.GetBudgets()
            .Where(
                b => b.Month == DateTime.Today.Month &&
                b.Year == DateTime.Today.Year)
            .ToList();

        if (budgets.Count == 0)
        {
            AnsiConsole.MarkupLine(
            "[orange]No budgets have been created for this month.[/]"
        );

            return;
        }

        Table table = new();

        table.AddColumn("Category");
        table.AddColumn("Budget");
        table.AddColumn("Spent");
        table.AddColumn("Remaining");
        table.AddColumn("Usage");
        table.AddColumn("Status");

        foreach (var budget in budgets)
        {
            decimal spent = BudgetManager.GetSpentAmount(budget);
            decimal remaining = BudgetManager.GetRemainingAmount(budget);
            double usage = BudgetManager.GetUsagePercentage(budget);

            string status;
            string statusColor;

            if (BudgetManager.IsOverBudget(budget))
            {
                status = "Over Budget";
                statusColor = "red";
            }
            else if (usage >= 80)
            {
                status = "Near Limit";
                statusColor = "yellow";
            }
            else
            {
                status = "On Track";
                statusColor = "green";
            }

            table.AddRow(
               Markup.Escape(budget.Category.ToString()),
               budget.MonthlyLimit.ToString("C"),
               spent.ToString("C"),
               remaining.ToString("C"),
               $"{usage:F1}%",
               $"[{statusColor}]{status}[/]"
            );
        }

        AnsiConsole.Write(table);
    }
}

void ShowInvestmentEducation()
{
    while (true)
    {
        AnsiConsole.Clear();

        AnsiConsole.Write(
            new FigletText("Investments")
                .Centered()
                .Color(Color.Blue)
        );

        string choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title("[blue]Investment Education[/]")
                .AddChoices(
                    "Browse Investment Options",
                    "Return to Main Menu"
                )
        );

        switch (choice)
        {
            case "Browse Investment Options":
                ShowInvestmentOptions();
                break;

            case "Return to Main Menu":
                return;
        }

        AnsiConsole.MarkupLine(
            "\n[grey]Press Enter to continue...[/]"
        );

        Console.ReadLine();
    }
}

void ShowInvestmentOptions()
{
    AnsiConsole.Clear();

    AnsiConsole.Write(
        new Rule("[blue]AVAILABLE INVESTMENT OPTIONS[/]")
    );

    var investments = InvestmentCatalog.GetAllInvestments();

    Table table = new Table();

    table.AddColumn("ID");
    table.AddColumn("Investment");
    table.AddColumn("Risk Level");
    table.AddColumn("Minimum Investment");

    foreach (var investment in investments)
    {
        string riskColor = investment.RiskLevel switch
        {
            SmartMoney.Core.Enums.InvestmentRisk.Low => "green",
            SmartMoney.Core.Enums.InvestmentRisk.Moderate => "yellow",
            SmartMoney.Core.Enums.InvestmentRisk.High => "red",
            _ => "white"
        };

        table.AddRow(
            investment.Id.ToString(),
            Markup.Escape(investment.Name),
            $"[{riskColor}]{investment.RiskLevel}[/]",
            investment.MinimumInvestment.ToString("C")
        );
    }

    AnsiConsole.Write(table);

    string selectedName = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("\n[blue]Select an investment to learn more:[/]")
            .AddChoices(
                investments.Select(i => i.Name)
                    .Append("Return")
            )
    );

    if (selectedName == "Return")
        return;

    var selectedInvestment = investments
        .FirstOrDefault(i => i.Name == selectedName);

    if (selectedInvestment != null)
    {
        ShowInvestmentDetails(selectedInvestment);
    }
}

void ShowInvestmentDetails(SmartMoney.Core.Models.InvestmentOption investment)
{
    AnsiConsole.Clear();

    string riskColor = investment.RiskLevel switch
    {
        SmartMoney.Core.Enums.InvestmentRisk.Low => "green",
        SmartMoney.Core.Enums.InvestmentRisk.Moderate => "yellow",
        SmartMoney.Core.Enums.InvestmentRisk.High => "red",
        _ => "white"
    };

    AnsiConsole.Write(
        new Rule($"[blue]{Markup.Escape(investment.Name)}[/]")
    );

    AnsiConsole.MarkupLine(
        $"\n[bold]Description:[/] " +
        $"{Markup.Escape(investment.Description)}"
    );

    AnsiConsole.MarkupLine(
        $"\n[bold]Risk Level:[/] [{riskColor}]" +
        $"{investment.RiskLevel}[/]"
    );

    AnsiConsole.MarkupLine(
        $"\n[bold]Illustrative Minimum Investment:[/] " +
        $"{investment.MinimumInvestment:C}"
    );

    AnsiConsole.MarkupLine(
        $"\n[green bold]Potential Benefits:[/]"
    );

    AnsiConsole.MarkupLine(
        Markup.Escape(investment.PotentialBenefits)
    );

    AnsiConsole.MarkupLine(
        $"\n[red bold]Potential Risks:[/]"
    );

    AnsiConsole.MarkupLine(
        Markup.Escape(investment.PotentialRisks)
    );

    AnsiConsole.MarkupLine(
        "\n[grey]Educational information only. " +
        "Investment values and returns are not guaranteed.[/]"
    );
}
using SmartMoney.Core.Enums;
using SmartMoney.Core.Models;
using SmartMoney.Models;
using System.Linq;

namespace SmartMoney.Core.Services
{
    public class BudgetManager
    {
        private readonly List<Budget> myBudgetList = new();

        private int nextId = 1;

        private readonly ExpenseTracker myExpenseTracker;

        public BudgetManager(ExpenseTracker expenseTracker)
        {
            // checking for null
            ArgumentNullException.ThrowIfNull(expenseTracker);
            myExpenseTracker = expenseTracker;
        }

        public bool AddBudget(
            ExpenseCategory category,
            decimal monthlylimit,
            int month,
            int year)
        {
            bool alreadyExist = myBudgetList.Any(
                b => b.Category == category &&
                b.Month == month &&
                b.Year == year);

            if (alreadyExist)
            {
                return false;
            }

            // Instantiate Budget obj.
            Budget myBudget = new Budget(
                nextId++,
                category,
                monthlylimit,
                month,
                year);

            // Adding myBudget to myBudgetList.
            myBudgetList.Add(myBudget);

            return true;
        }

        // Get all budgets
        public IReadOnlyList<Budget> GetBudgets()
        {
            return myBudgetList.AsReadOnly();
        }

        // Spending calculation for a budget
        // retrieve the transaction collection, selects expense,
        // filters by category, month, and year. 
        // find the sum of filtered expense amounts
        public decimal GetSpentAmount(Budget budget)
        {
            return myExpenseTracker.GetTransactions()
                .OfType<ExpenseTransaction>()
                .Where(t => t.Category == budget.Category &&
                        t.Date.Month == budget.Month &&
                        t.Date.Year == budget.Year)
                .Sum(t => t.Amount);
        }

        // Remaing budget calculation
        public decimal GetRemainingAmount(Budget budget)
        {
            return budget.MonthlyLimit - GetSpentAmount(budget);
        }

        // Check if spending is over monthly budget
        public bool IsOverBudget(Budget budget)
        {
            return budget.MonthlyLimit < GetSpentAmount(budget);
        }

        // Percentage of used budget
        public double GetUsagePercentage(Budget budget)
        {
            decimal percentage = GetSpentAmount(budget) / budget.MonthlyLimit * 100m;
            return (double)percentage;
        }
    }
}

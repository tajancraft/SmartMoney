using SmartMoney.Core.Enums;
using SmartMoney.Core.Models;
using System.Linq;

namespace SmartMoney.Core.Services
{
    public class ExpenseTracker
    {
        private readonly List<Transaction> myTransactions = new();
        private int nextId = 1;

        // add income
        public void AddIncome(
            decimal amount, 
            string description, 
            string source)
        {
            // create IncomeTransaction obj and store data
            IncomeTransaction income = new IncomeTransaction(
                nextId++, 
                amount, 
                description, 
                source, 
                DateTime.Today);

            // add to the List.
            myTransactions.Add(income);
        }

        // add expense
        public void AddExpense(
            decimal amount, 
            string description, 
            ExpenseCategory category)
        {
            ExpenseTransaction expense = new ExpenseTransaction(
                nextId++,
                amount,
                description,
                category,
                DateTime.Today);

            myTransactions.Add(expense);
        }

        // total income
        public decimal GetTotalIncome()
        {
            // filters obj instances of type IncomeTransaction and sum its amount
            decimal incomeTotal = myTransactions.OfType<IncomeTransaction>().Sum(t => t.Amount);
            return incomeTotal;
        }

        // total expense
        public decimal GetTotalExpenses()
        {
            return myTransactions.OfType<ExpenseTransaction>().Sum(t => t.Amount);
        }

        // get transactions
        public IReadOnlyList<Transaction> GetTransactions()
        {
            return myTransactions.AsReadOnly();
        }

        // get current balance
        public decimal GetBalance()
        {
            return myTransactions.Sum(t => t.GetSubtotal());
        }
    }
    
}

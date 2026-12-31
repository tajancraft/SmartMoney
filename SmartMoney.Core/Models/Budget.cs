using SmartMoney.Core.Enums;

namespace SmartMoney.Models
{
    public class Budget
    {
        public int Id { get; private set; }

        public ExpenseCategory Category { get; private set; }

        public int Month { get; private set; }

        public int Year { get; private set; }

        public decimal MonthlyLimit { get; private set; }

        public Budget(
            int id,
            ExpenseCategory category,
            decimal monthlyLimit,
            int month,
            int year)
        {
            if (id <= 0)
                throw new ArgumentException("ID must be positive.");

            if (monthlyLimit <= 0)
                throw new ArgumentException("Budget limit must be greater than zero.");

            if (month < 1 || month > 12)
                throw new ArgumentException("Invalid month.");

            if (year < 1)
                throw new ArgumentException("Invalid year.");

            Id = id;
            Category = category;
            MonthlyLimit = monthlyLimit;
            Month = month;
            Year = year;
        }

        public void UpdateLimit(decimal newLimit)
        {
            if (newLimit <= 0)
                throw new ArgumentException("Budget limit must be greater than zero.");

            MonthlyLimit = newLimit;
        }
    }
}

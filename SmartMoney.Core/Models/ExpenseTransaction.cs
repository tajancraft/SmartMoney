using SmartMoney.Core.Enums;

namespace SmartMoney.Core.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class ExpenseTransaction : Transaction
    {
        public ExpenseCategory Category { get; private set; }

        public override string TransactionType => "Expense";

        public ExpenseTransaction(
            int id, 
            decimal amount, 
            string description, 
            ExpenseCategory category, 
            DateTime date) 
            : base(id, amount, description, date)
        {
            Category = category;
        }
        
        public override decimal GetSubtotal()
        {
            return -Amount;
        }

    }
}

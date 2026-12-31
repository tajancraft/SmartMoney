namespace SmartMoney.Core.Models
{
    public class IncomeTransaction : Transaction
    {
        public string IncomeSource { get; private set; }

        public override string TransactionType => "Income";

        public IncomeTransaction(
            int id, decimal amount, 
            string description, 
            string incomeSource, 
            DateTime date) 
            : base(id, amount, description, date)
        {
            if (string.IsNullOrEmpty(incomeSource))
            {
                throw new ArgumentException("Income source is required.", nameof(incomeSource));
            }
            //ArgumentNullException.ThrowIfNullOrEmpty(source);

            IncomeSource = incomeSource;
        }

        
        public override decimal GetSubtotal()
        {
            return Amount;
        }
    }
}

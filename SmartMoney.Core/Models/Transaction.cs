namespace SmartMoney.Core.Models
{
    public abstract class Transaction
    {
        public int Id { get; private set; }

        public decimal Amount { get; private set; }

        public string Description { get; private set; }

        public abstract string  TransactionType { get; }

        public DateTime Date { get; private set; }

        protected Transaction(int id, decimal amount, string description, DateTime date)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(id);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
            ArgumentException.ThrowIfNullOrWhiteSpace(description);

            Id = id;
            Amount = amount;
            Description = description;
            Date = date;
        }

        public abstract decimal GetSubtotal();
        
    }

}

using System;
using System.Collections.Generic;
using System.Text;

namespace SmartMoney.Models
{
    public class ReceiptData
    {
        public string MerchantName { get; set; }

        public DateTime? TransactionDate { get; set; }

        public decimal TotalAmount { get; set; }

        public decimal TaxAmount { get; set; }
    }
}
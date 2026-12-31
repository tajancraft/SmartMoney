using SmartMoney.Core.Enums;
using SmartMoney.Core.Models;
using System.Runtime.CompilerServices;

namespace SmartMoney.Core.Services
{
    public class InvestmentLibrary
    {
        public readonly List<InvestmentOption> myInvestments = new();

        public InvestmentLibrary()
        {
            InitializeInvestmentOptions();
        }
        private void InitializeInvestmentOptions()
        {
            myInvestments.Add(new InvestmentOption(
                1,
                "Savings Account",
                "A bank account designed to hold your money for a minimun interest back to you.",
                InvestmentRisk.Low,
                0m,
                "Low risk",
                "minimal earnings"));

            myInvestments.Add(new InvestmentOption(
                2,
                "Certificate of Deposit (CD)",
                "A bank deposit that earns interest for a fixed term.",
                InvestmentRisk.Low,
                500m,
                "Predictable interest and generally low risk.",
                "Early withdrawal may result in penalties."
            ));

            myInvestments.Add(new InvestmentOption(
                3,
                "Bonds",
                "Debt securities issued by governments or companies.",
                InvestmentRisk.Low,
                100m,
                "Potentially predictable interest payments.",
                "Credit risk, interest-rate risk, and inflation risk."
            ));

            myInvestments.Add(new InvestmentOption(
                4,
                "Exchange-Traded Funds (ETFs)",
                "Funds that hold a collection of investments and trade on exchanges.",
                InvestmentRisk.Moderate,
                50m,
                "Diversification and convenient trading.",
                "Market prices can decline, and fees may apply."
            ));

            myInvestments.Add(new InvestmentOption(
                5,
                "Mutual Funds",
                "Investment funds that pool money from multiple investors.",
                InvestmentRisk.Moderate,
                100m,
                "Professional management and diversification.",
                "Market losses and management fees."
            ));

            myInvestments.Add(new InvestmentOption(
                6,
                "Stocks",
                "Shares representing ownership in a company.",
                InvestmentRisk.High,
                10m,
                "Potential for capital appreciation and dividends.",
                "Share prices can fall significantly."
            ));
        }
        public IReadOnlyList<InvestmentOption> GetAllInvestments()
        {
            return myInvestments.AsReadOnly();
        }

        public InvestmentOption? GetInvestmentById(int id)
        {
            return myInvestments.FirstOrDefault(i => i.Id == id);
        }
    }
}

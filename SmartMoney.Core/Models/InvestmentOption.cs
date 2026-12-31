using SmartMoney.Core.Enums;

namespace SmartMoney.Core.Models
{
    public class InvestmentOption
    {
        public int Id { get; private set; }

        public string Name { get; private set; }

        public string Description { get; private set; }

        public InvestmentRisk RiskLevel { get; private set; }

        public decimal MinimumInvestment { get; private set; }

        public string PotentialBenefits { get; private set; }

        public string PotentialRisks { get; private set; }

        public InvestmentOption(
            int id,
            string name,
            string description,
            InvestmentRisk riskLevel,
            decimal minimumInvestment,
            string potentialBenefits,
            string potentialRisks)
        {
            if (id <= 0)
                throw new ArgumentException("ID must be positive.");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name is required.");

            if (minimumInvestment < 0)
                throw new ArgumentException(
                    "Minimum investment cannot be negative.");

            Id = id;
            Name = name;
            Description = description;
            RiskLevel = riskLevel;
            MinimumInvestment = minimumInvestment;
            PotentialBenefits = potentialBenefits;
            PotentialRisks = potentialRisks;
        }
    }
}

using System;

namespace GenericSpecifications_Homework
{
    public class LoanApplication
    {
        public string Id { get; set; }
        public int CreditScore { get; }
        public decimal Income { get; }
        public double EmployedYears { get; }
        public bool HasCollateral { get; }
        public bool HasBankruptcy { get; }

        public LoanApplication(string id, int creditScore, decimal income, double employedYears, bool hasCollateral, bool hasBankruptcy)
        {
            Id = id;
            CreditScore = creditScore;
            Income = income;
            EmployedYears = employedYears;
            HasCollateral = hasCollateral;
            HasBankruptcy = hasBankruptcy;
        }
    }
}
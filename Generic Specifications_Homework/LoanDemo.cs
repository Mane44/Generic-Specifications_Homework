using GenericSpecifications_Homework;
using System;

namespace GenericSpecifications_Homework
{
    public static class LoanDemo
    {
        public static void Run()
        {
            var applications = new LoanApplication[]
            {
                new LoanApplication("A-01", 720, 4200m, 3, true, false),
                new LoanApplication("A-02", 680, 2800m, 3, true, false),
                new LoanApplication("A-03", 590, 3100m, 3, true, false),
                new LoanApplication("A-04", 710, 1900m, 3, true, false),
                new LoanApplication("A-05", 640, 3500m, 3, true, false),
                new LoanApplication("A-06", 670, 3400m, 3, true, false),
            };

            ISpecification<LoanApplication> goodCredit = ISpecification.Create<LoanApplication>(a => a.CreditScore >= 700);
            ISpecification<LoanApplication> fairCredit = new PropertyInRangeSpecification<LoanApplication, int>(a => a.CreditScore, 650, 699);
            ISpecification<LoanApplication> sufficientIncome = ISpecification.Create<LoanApplication>(a => a.Income >= 3000m);
            ISpecification<LoanApplication> stableEmployment = ISpecification.Create<LoanApplication>(a => a.EmployedYears >= 2);
            ISpecification<LoanApplication> hasCollateral = ISpecification.Create<LoanApplication>(a => a.HasCollateral);
            ISpecification<LoanApplication> noBankruptcy = ISpecification.Create<LoanApplication>(a => !a.HasBankruptcy);

            ISpecification<LoanApplication> approved = ISpecification.AllOf(goodCredit, sufficientIncome, stableEmployment, hasCollateral, noBankruptcy);
            ISpecification<LoanApplication> manualReview = ISpecification.AllOf(fairCredit, sufficientIncome, stableEmployment, hasCollateral, noBankruptcy);

            Console.WriteLine("--Loan approval rules");

            foreach (var app in applications)
            {
                string decision;
                if (approved.IsSatisfiedBy(app))
                {
                    decision = "APPROVED";
                }
                else if (manualReview.IsSatisfiedBy(app))
                {
                    decision = "MANUAL REVIEW";
                }
                else
                {
                    decision = "REJECTED";
                }

                Console.WriteLine($"{app.Id}: score={app.CreditScore}, income={app.Income} -> {decision}");
            }
        }
    }
}
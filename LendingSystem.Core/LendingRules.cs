using System;
using System.Collections.Generic;

namespace LendingSystem.Core
{
    public abstract class User
    {
        public virtual bool CanManage { get { return false; } }
        public virtual bool CanReview { get { return false; } }
        public virtual bool CanCollect { get { return false; } }
        public static User From(string role)
        {
            switch ((role ?? "").ToLowerInvariant())
            {
                case "admin": return new Admin();
                case "loan officer": return new LoanOfficer();
                case "cashier": return new Cashier();
                case "borrower": return new Borrower();
                default: throw new UnauthorizedAccessException();
            }
        }
    }
    public sealed class Admin : User
    {
        public override bool CanManage => true;
        public override bool CanReview => true;
        public override bool CanCollect => true;
    }
    public sealed class LoanOfficer : User { public override bool CanReview => true; }
    public sealed class Cashier : User { public override bool CanCollect => true; }
    public sealed class Borrower : User { }

    public sealed class Guarantor
    {
        public string Name { get; set; }
        public string Contact { get; set; }
    }

    public sealed class CustomerDetails
    {
        public string Employer { get; set; }
        public decimal Income { get; set; }
        public DateTime? Since { get; set; }
        public List<Guarantor> Guarantors { get; } = new List<Guarantor>();
        public string Category { get; set; } = "Regular";
        public string Reason { get; set; }
    }

    public sealed class CreditScore
    {
        public decimal? History, Utilization, Length, Stability;
        public int? Points
        {
            get
            {
                var score = History * .35m + Utilization * .30m + Length * .15m + Stability * .20m;
                return score.HasValue ? (int?)Math.Round(score.Value, 0, MidpointRounding.AwayFromZero) : null;
            }
        }
        public IList<string> Factors()
        {
            return new[] { "On-time installments (35%)   " + Display(History),
                "Available principal share (30%)   " + Display(Utilization),
                "Credit history length (15%)   " + Display(Length),
                "Income stability (20%)   " + Display(Stability) };
        }
        private static string Display(decimal? value) => value.HasValue ? value.Value.ToString("N1") + " / 100" : "Insufficient data";
    }

    public static class CreditScoreCalculator
    {
        public static CreditScore Calculate(int due, int onTime, decimal principal, decimal outstanding,
            int? months, int? employmentMonths)
        {
            return new CreditScore {
                History = due > 0 ? 100m * onTime / due : (decimal?)null,
                Utilization = principal > 0 ? Math.Max(0m, 100m * (1m - outstanding / principal)) : (decimal?)null,
                Length = Scale(months, 60), Stability = Scale(employmentMonths, 24)
            };
        }
        private static decimal? Scale(int? months, int full)
            => months.HasValue ? Math.Min(100m, Math.Max(0, months.Value) * 100m / full) : (decimal?)null;
    }
}

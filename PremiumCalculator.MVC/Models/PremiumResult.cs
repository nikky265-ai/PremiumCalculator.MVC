namespace PremiumCalculator.MVC.Models
{
    public class PremiumResult
    {
        public decimal MonthlyPremium { get; set; }
        public decimal OccupationFactor { get; set; }
        public int AgeNextBirthday { get; set; }
        public decimal DeathSumInsured { get; set; }
    }
}

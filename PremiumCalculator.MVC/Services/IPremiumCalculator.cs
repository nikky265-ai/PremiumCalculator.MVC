namespace PremiumCalculator.MVC.Services
{
    public interface IPremiumCalculator
    {
        /// <summary>
        /// Calculates monthly premium using the formula:
        /// MonthlyPremium = ((deathSumInsured * occupationFactor * ageNextBirthday) / 1000) * 12
        /// Throws ArgumentException for invalid inputs.
        /// </summary>
        decimal CalculateMonthlyPremium(decimal deathSumInsured, decimal occupationFactor, int ageNextBirthday);
    }
}

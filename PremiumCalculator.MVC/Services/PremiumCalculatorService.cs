using System;

namespace PremiumCalculator.MVC.Services
{
    public class PremiumCalculatorService : IPremiumCalculator
    {
        public decimal CalculateMonthlyPremium(decimal deathSumInsured, decimal occupationFactor, int ageNextBirthday)
        {
            // Validate inputs
            if (deathSumInsured <= 0)
                throw new ArgumentException("DeathSumInsured must be greater than zero.", nameof(deathSumInsured));
            if (occupationFactor <= 0)
                throw new ArgumentException("Occupation factor must be greater than zero.", nameof(occupationFactor));
            if (ageNextBirthday <= 0)
                throw new ArgumentException("AgeNextBirthday must be greater than zero.", nameof(ageNextBirthday));
            if (ageNextBirthday > 150)
                throw new ArgumentException("AgeNextBirthday is out of reasonable bounds.", nameof(ageNextBirthday));

            // Formula: ((DeathSumInsured * Factor * Age) / 1000) * 12
            decimal raw = (deathSumInsured * occupationFactor * ageNextBirthday) / 1000m;
            decimal monthly = raw * 12m;

            return decimal.Round(monthly, 2, MidpointRounding.AwayFromZero);
        }
    }
}

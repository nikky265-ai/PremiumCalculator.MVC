using NUnit.Framework;
using PremiumCalculator.MVC.Services;
using System;
using Xunit;
using TheoryAttribute = NUnit.Framework.TheoryAttribute;

namespace PremiumCalculator.Tests
{
    public class PremiumCalculatorServiceTests
    {
        private readonly PremiumCalculatorService _svc = new PremiumCalculatorService();
        public static void Main(string[] args)
        {
            Console.WriteLine("Manual execution of PremiumCalculatorServiceTests.Main()");
            var svc = new PremiumCalculatorService();

            var result = svc.CalculateMonthlyPremium(100000, 1.5m, 30);
            Console.WriteLine("Manual Test => Premium: " + result);

            Console.WriteLine("Main finished. Use `dotnet test` to run automated xUnit tests.");
        }

        [Theory]
        [InlineData(100000, 1.5, 30, 54000.00)]
        [InlineData(50000, 2.25, 40, 54000.00)]
        [InlineData(1000, 11.5, 1, 138.00)]
        public void CalculateMonthlyPremium_ReturnsExpected(decimal sum, decimal factor, int age, decimal expected)
        {
            var result = _svc.CalculateMonthlyPremium(sum, factor, age);
            Assert.Equals(expected, result);
        }

        [Theory]
        [InlineData(0, 1.5, 30)]
        [InlineData(-1000, 1.5, 30)]
        public void CalculateMonthlyPremium_InvalidSum_Throws(decimal sum, decimal factor, int age)
        {
            var ex = Assert.Throws<ArgumentException>(() => _svc.CalculateMonthlyPremium(sum, factor, age));
            Assert.That(ex, Is.Not.Null);
            Assert.That(ex!.Message, Does.Contain("DeathSumInsured").IgnoreCase);
        }

        [Theory]
        [InlineData(100000, 0, 30)]
        [InlineData(100000, -1.5, 30)]
        public void CalculateMonthlyPremium_InvalidFactor_Throws(decimal sum, decimal factor, int age)
        {
            var ex = Assert.Throws<ArgumentException>(() => _svc.CalculateMonthlyPremium(sum, factor, age));
            Assert.That(ex, Is.Not.Null);
            Assert.That(ex!.Message, Does.Contain("Occupation factor").IgnoreCase);
        }

        [Theory]
        [InlineData(100000, 1.5, 0)]
        [InlineData(100000, 1.5, -1)]
        [InlineData(100000, 1.5, 151)]
        public void CalculateMonthlyPremium_InvalidAge_Throws(decimal sum, decimal factor, int age)
        {
            var ex = Assert.Throws<ArgumentException>(() => _svc.CalculateMonthlyPremium(sum, factor, age));
            Assert.That(ex, Is.Not.Null);
            Assert.That(ex!.Message, Does.Contain("AgeNextBirthday").IgnoreCase);
        }
    }
}

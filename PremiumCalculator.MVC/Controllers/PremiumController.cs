using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using PremiumCalculator.MVC.Models;
using PremiumCalculator.MVC.Services;
using System;

namespace PremiumCalculator.MVC.Controllers
{
    public class PremiumController : Controller
    {
        private readonly IOccupationService _occupationService;
        private readonly IPremiumCalculator _premiumCalculator;
        private readonly ILogger<PremiumController> _logger;

        public PremiumController(IOccupationService occupationService, IPremiumCalculator premiumCalculator, ILogger<PremiumController> logger)
        {
            _occupationService = occupationService;
            _premiumCalculator = premiumCalculator;
            _logger = logger;
        }

        // GET: /Premium/Index
        public IActionResult Index()
        {
            ViewBag.Occupations = _occupationService.GetAll();
            return View(new MemberViewModel());
        }

        // POST: /Premium/Calculate
        [HttpPost]
        public IActionResult Calculate([FromBody] MemberViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var occ = _occupationService.GetByOccupation(model.UsualOccupation);
                if (occ == null)
                    return BadRequest(new { error = $"Occupation '{model.UsualOccupation}' not found." });

                decimal monthlyPremium = _premiumCalculator.CalculateMonthlyPremium(model.DeathSumInsured, occ.Factor, model.AgeNextBirthday);

                var result = new PremiumResult
                {
                    MonthlyPremium = monthlyPremium,
                    OccupationFactor = occ.Factor,
                    AgeNextBirthday = model.AgeNextBirthday,
                    DeathSumInsured = model.DeathSumInsured
                };

                return Ok(result);
            }
            catch (ArgumentException aex)
            {
                _logger.LogWarning(aex, "Validation error when calculating premium.");
                return BadRequest(new { error = aex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error when calculating premium.");
                return StatusCode(500, new { error = "An unexpected error occurred. Please try again later." });
            }
        }
    }
}

using Microsoft.AspNetCore.Mvc;

namespace PremiumCalculator.MVC.Controllers
{
    public class PremiumController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

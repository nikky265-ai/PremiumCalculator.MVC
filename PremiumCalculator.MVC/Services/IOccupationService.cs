using System.Collections.Generic;
using PremiumCalculator.MVC.Models;

namespace PremiumCalculator.MVC.Services
{
    public interface IOccupationService
    {
        IEnumerable<OccupationDefinition> GetAll();
        OccupationDefinition GetByOccupation(string occupation);
    }
}

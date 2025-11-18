using System;
using System.Collections.Generic;
using System.Linq;
using PremiumCalculator.MVC.Models;

namespace PremiumCalculator.MVC.Services
{
    public class OccupationService : IOccupationService
    {
        private static readonly List<OccupationDefinition> _defs = new()
        {
            new() { Occupation = "Cleaner", Rating = "Light Manual", Factor = 11.50m },
            new() { Occupation = "Doctor", Rating = "Professional", Factor = 1.50m },
            new() { Occupation = "Author", Rating = "White Collar", Factor = 2.25m },
            new() { Occupation = "Farmer", Rating = "Heavy Manual", Factor = 31.75m },
            new() { Occupation = "Mechanic", Rating = "Heavy Manual", Factor = 31.75m },
            new() { Occupation = "Florist", Rating = "Light Manual", Factor = 11.50m },
            new() { Occupation = "Other", Rating = "Heavy Manual", Factor = 31.75m }
        };

        public IEnumerable<OccupationDefinition> GetAll() => _defs;

        public OccupationDefinition GetByOccupation(string occupation)
        {
            if (occupation == null) return null;
            return _defs.FirstOrDefault(x => x.Occupation.Equals(occupation, StringComparison.OrdinalIgnoreCase));
        }
    }
}

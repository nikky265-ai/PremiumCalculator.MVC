using System.ComponentModel.DataAnnotations;

namespace PremiumCalculator.MVC.Models
{
    public class MemberViewModel
    {
        [Required]
        [Display(Name = "Full name")]
        public string Name { get; set; }

        [Required]
        [Range(0, 150)]
        [Display(Name = "Age (next birthday)")]
        public int AgeNextBirthday { get; set; }

        [Required]
        [RegularExpression(@"^(0[1-9]|1[0-2])\/\d{4}$", ErrorMessage = "Date of birth must be in MM/YYYY format")]
        [Display(Name = "Date of Birth (MM/YYYY)")]
        public string DateOfBirth { get; set; }

        [Required]
        [Display(Name = "Usual Occupation")]
        public string UsualOccupation { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Death sum insured must be > 0")]
        [Display(Name = "Death Sum Insured")]
        public decimal DeathSumInsured { get; set; }
    }
}

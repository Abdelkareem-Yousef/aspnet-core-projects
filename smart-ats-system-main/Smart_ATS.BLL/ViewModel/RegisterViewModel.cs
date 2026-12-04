using Smart_ATS.DAL.Enums;
using System.ComponentModel.DataAnnotations;

namespace Smart_ATS.BLL.ViewModel
{
    public class RegisterViewModel : IValidatableObject
    {
        [Required(ErrorMessage = "Enter your full name")]
        [StringLength(100)]
        [Display(Name = "Full name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Phone]
        [Display(Name = "Phone (optional)")]
        public string? Phone { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Compare(nameof(Password), ErrorMessage = "Passwords don't match")]
        [Display(Name = "Confirm password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        /// <summary>Candidate or Recruiter. Admin accounts are never created through this form.</summary>
        [Display(Name = "I am a")]
        public UserRole AccountType { get; set; } = UserRole.Candidate;

        /// <summary>Required for recruiters.</summary>
        [StringLength(150)]
        [Display(Name = "Company name")]
        public string? CompanyName { get; set; }

        /// <summary>FR-PRIV-01: consent to processing the CV data.</summary>
        [Display(Name = "I agree to my CV and profile data being processed to match me with jobs")]
        public bool AcceptConsent { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (AccountType == UserRole.Admin)
                yield return new ValidationResult("Choose Candidate or Recruiter.", new[] { nameof(AccountType) });

            if (AccountType == UserRole.Recruiter && string.IsNullOrWhiteSpace(CompanyName))
                yield return new ValidationResult("Company name is required for recruiters.", new[] { nameof(CompanyName) });

            if (!AcceptConsent)
                yield return new ValidationResult("You need to accept the data-processing consent to register.", new[] { nameof(AcceptConsent) });
        }
    }
}

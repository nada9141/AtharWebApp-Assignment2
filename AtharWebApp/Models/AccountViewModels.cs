using System.ComponentModel.DataAnnotations;

namespace AtharWebApp.Models
{
    // Data sent by the Sign in form
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email must be filled out.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [Display(Name = "Email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password must be filled out.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember my email on this device")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }

    // Data sent by the New account form
    public class SignupViewModel
    {
        [Required(ErrorMessage = "Name must be filled out.")]
        [StringLength(40, ErrorMessage = "Name can be at most 40 characters.")]
        [Display(Name = "Full name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email must be filled out.")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address.")]
        [StringLength(100)]
        [Display(Name = "Email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile number must be filled out.")]
        [RegularExpression(@"^05[0-9]{8}$", ErrorMessage = "Mobile number must look like 05xxxxxxxx.")]
        [Display(Name = "Mobile number")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose your city.")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password must be filled out.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your password.")]
        [Compare("Password", ErrorMessage = "The passwords do not match.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose a preferred field.")]
        [Display(Name = "Preferred field")]
        public string Interest { get; set; } = string.Empty;

        [Range(typeof(bool), "true", "true", ErrorMessage = "You must agree to the terms of use.")]
        [Display(Name = "I agree to the terms of use")]
        public bool AgreeTerms { get; set; }
    }

    // Data sent by the "Update my details" form on the profile page
    public class ProfileViewModel
    {
        [Required(ErrorMessage = "Name must be filled out.")]
        [StringLength(40)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mobile number must be filled out.")]
        [RegularExpression(@"^05[0-9]{8}$", ErrorMessage = "Mobile number must look like 05xxxxxxxx.")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose your city.")]
        public string City { get; set; } = string.Empty;

        public string? Interest { get; set; }
    }
}

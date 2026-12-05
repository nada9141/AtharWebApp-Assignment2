using System.ComponentModel.DataAnnotations;

namespace AtharWebApp.Models
{
    // A user account created from the "New account" page
    public class Volunteer
    {
        public int Id { get; set; }

        [Required]
        [StringLength(40)]
        [Display(Name = "Full name")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        [Display(Name = "Mobile number")]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string City { get; set; } = string.Empty;

        [StringLength(30)]
        [Display(Name = "Preferred field")]
        public string? Interest { get; set; }

        // Only the hashed password is saved, never the password itself
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Display(Name = "Member since")]
        public DateTime CreatedAt { get; set; }

        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();

        public Volunteer()
        {
        }
    }
}

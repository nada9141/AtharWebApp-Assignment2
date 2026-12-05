using System.ComponentModel.DataAnnotations;

namespace AtharWebApp.Models
{
    // A volunteering opportunity posted by a charity
    public class Opportunity
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Please enter the opportunity title.")]
        [StringLength(100)]
        [Display(Name = "Opportunity")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please enter the organization name.")]
        [StringLength(100)]
        public string Organization { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please choose a city.")]
        [StringLength(50)]
        public string City { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime Date { get; set; }

        [Range(1, 24, ErrorMessage = "Hours must be between 1 and 24.")]
        public int Hours { get; set; }

        [Range(0, 500, ErrorMessage = "Seats must be between 0 and 500.")]
        [Display(Name = "Seats left")]
        public int Seats { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        // The volunteers who signed up for this opportunity
        public ICollection<Registration> Registrations { get; set; } = new List<Registration>();

        public Opportunity()
        {
        }
    }
}

namespace AtharWebApp.Models
{
    // Links a volunteer to an opportunity they signed up for
    public class Registration
    {
        public int Id { get; set; }

        public int VolunteerId { get; set; }
        public Volunteer? Volunteer { get; set; }

        public int OpportunityId { get; set; }
        public Opportunity? Opportunity { get; set; }

        public DateTime RegisteredAt { get; set; }
    }
}

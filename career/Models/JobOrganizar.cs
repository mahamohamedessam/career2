namespace career.Models
{
    public class JobOrganizar
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Company { get; set; }
        public string JobTitle { get; set; }
        public string Link { get; set; }
       // public string Status { get; set; } 
        public string Notes { get; set; }
        public DateTime Deadline { get; set; }

        public User User { get; set; }
        public JobStatus JobStatus { get; set; }
    }

    public enum JobStatus
    {
        NotApplied,
        Applied,
        Interview,
        Offer,
        Rejected
    }
}

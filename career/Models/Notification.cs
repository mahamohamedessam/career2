namespace career.Models
{
    public class Notification
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public Boolean IsRead { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime ReadAt
        {
            get; set;

        }
        public type Type { get; set; }
        public User User { get; set; }
       
    }

    public enum type
    {
        Goal,
        Habit,
        Journal,
        JobApplication
    }
}

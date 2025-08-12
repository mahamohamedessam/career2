namespace career.Models
{
    public class JournalEntry
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string EncryptedText { get; set; }

        public string audiofile { get; set; }

        public string picturepath { get; set; }
        public DateTime CreatedAt { get; set; }

        public User User { get; set; }
        public Mood Mood { get; set; }
    }

    public enum Mood
    {
        Happy,
        Sad,
        Natural
    }

}

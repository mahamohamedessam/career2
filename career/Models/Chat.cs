namespace career.Models
{
    public class Chat
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string ChatName { get; set; }
        public DateTime CreatedAt { get; set; }

        public User User { get; set; }
    }
}

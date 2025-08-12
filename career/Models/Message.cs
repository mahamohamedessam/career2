namespace career.Models
{
    public class Message
    {
        public int Id { get; set; }
        public int ChatId { get; set; }
        public string UserMass { get; set; }
        public string AiResponse { get; set; }
        public Chat chat { get; set; }

    }
}

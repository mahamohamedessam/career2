namespace career.Models
{
    public class Habit
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public string Title { get; set; }
       
        public int StreakCount { get; set; }
        public int XP { get; set; }
        public int NumOfMakeHabits { get; set; }
        public DateTime LastUpdated { get; set; }

        public User User { get; set; }
        public Frequancy Frequancy { get; set; }
    }

     public enum Frequancy
    {
        Daily,
        Weekly
    }
}

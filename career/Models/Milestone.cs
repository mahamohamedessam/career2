namespace career.Models
{
    public class Milestone
    {
        public int Id { get; set; }
        public int GoalId { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime startAt { get; set; }
        public int orderIndex { get; set; }
        public DateTime Deadline { get; set; }

        public CareerGoal Goal { get; set; }
        public MilestoneStatus MilestoneStatus { get; set; }
    }

    public enum MilestoneStatus
    {
        NotStarted,
        InProgress,
        Completed
    }
}

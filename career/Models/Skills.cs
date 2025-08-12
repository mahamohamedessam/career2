namespace career.Models
{
    public class Skills
    {
        public int Id { get; set; }
        public int GoalId { get; set; }
        public string SkillName { get; set; }
        public CareerGoal Goal { get; set; }

    }
}

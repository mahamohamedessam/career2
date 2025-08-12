using career.Models;
using Microsoft.EntityFrameworkCore;
namespace career.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options) : base(options) { }
        public DbSet<User> User { get; set; }
        public DbSet<Skills> skills { get; set; }
        public DbSet<Notification> Notification { get; set; }
        public DbSet<Milestone> Milestone { get; set; }
        public DbSet<Message> Message { get; set; }

        public DbSet<JournalEntry> JournalEntrie { get; set; }
        public DbSet<JobOrganizar> JobOrganizar { get; set; }
        public DbSet<Habit> habit { get; set; }
        public DbSet<Chat> Chat { get; set; }

        public DbSet<CareerGoal> CareerGoal { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Notification>()
           .Property(n => n.Type)
           .HasConversion<string>();

            modelBuilder.Entity<CareerGoal>()
           .Property(g => g.GoalStatus)
            .HasConversion<string>();

            modelBuilder.Entity<Habit>()
            .Property(g => g.Frequancy)
            .HasConversion<string>();

            modelBuilder.Entity<JobOrganizar>()
            .Property(g => g.JobStatus)
            .HasConversion<string>();

            modelBuilder.Entity<JournalEntry>()
          .Property(g => g.Mood)
           .HasConversion<string>();

            modelBuilder.Entity<CareerGoal>()
          .Property(g => g.GoalStatus)
           .HasConversion<string>();

            modelBuilder.Entity<Milestone>()
          .Property(g => g.MilestoneStatus)
           .HasConversion<string>();

            modelBuilder.Entity<Notification>()
           .Property(g => g.Type)
           .HasConversion<string>();

            foreach (var relationship in modelBuilder.Model.GetEntityTypes()
        .SelectMany(e => e.GetForeignKeys()))
            {
                
                if (relationship.DependentToPrincipal?.Name == "User")
                {
                    relationship.DeleteBehavior = DeleteBehavior.Cascade;
                }
                else
                {
                    relationship.DeleteBehavior = DeleteBehavior.Restrict;
                }
            }

            base.OnModelCreating(modelBuilder);
            

           
        }
    }
}

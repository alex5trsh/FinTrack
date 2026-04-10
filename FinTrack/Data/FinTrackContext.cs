using FinTrack.Models;
using Microsoft.EntityFrameworkCore;

namespace FinTrack.Data
{
    public class FinTrackContext: DbContext
    {
        public DbSet<User> Users { get; set; } = null!;

        public DbSet<Family> Families { get; set; } = null!;

        public DbSet<FamilyMember> FamilyMembers { get; set; } = null!;

        public DbSet<Account> Accounts { get; set; } = null!;

        public DbSet<Category> Categories { get; set; } = null!;

        public DbSet<Operation> Operations { get; set; } = null!;

        public DbSet<FinancialGoal> FinancialGoals { get; set; } = null!;

        public DbSet<Budget> Budgets { get; set; } = null!;

        public DbSet<Reminder> Reminders { get; set; } = null!;    

        public FinTrackContext()
        {
            //Database.EnsureDeleted();
            //Database.EnsureCreated();
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite("Data Source=FinTrack.db");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new FamilyConfiguration());
            modelBuilder.ApplyConfiguration(new FamilyMemberConfiguration());
            modelBuilder.ApplyConfiguration(new AccountConfiguration());
            modelBuilder.ApplyConfiguration(new CategoryConfiguration());
            modelBuilder.ApplyConfiguration(new OperationConfiguration());
            modelBuilder.ApplyConfiguration(new FinancialGoalConfiguration());
            modelBuilder.ApplyConfiguration(new BudgetConfiguration());
            modelBuilder.ApplyConfiguration(new ReminderConfiguration());
            // использование Fluent API
            base.OnModelCreating(modelBuilder);
        }
    }
}

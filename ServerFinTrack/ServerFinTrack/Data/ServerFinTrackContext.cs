using Microsoft.EntityFrameworkCore;
using ServerFinTrack.Models;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace ServerFinTrack.Data
{
    public class ServerFinTrackContext: DbContext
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

        public DbSet<EmailConfirmation> EmailConfirmations { get; set; } = null!;

        public ServerFinTrackContext(DbContextOptions <ServerFinTrackContext> options): base(options) 
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //modelBuilder.ApplyConfigurationsFromAssembly(typeof(ServerFinTrackContext).Assembly);
            modelBuilder.ApplyConfiguration(new UserConfiguration());
            modelBuilder.ApplyConfiguration(new FamilyConfiguration());
            modelBuilder.ApplyConfiguration(new FamilyMemberConfiguration());
            modelBuilder.ApplyConfiguration(new EmailConfirmationConfiguration());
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

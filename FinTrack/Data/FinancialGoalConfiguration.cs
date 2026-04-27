using FinTrack.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinTrack.Data
{
    public class FinancialGoalConfiguration : IEntityTypeConfiguration<FinancialGoal>
    {
        public void Configure(EntityTypeBuilder<FinancialGoal> builder)
        {
            builder.ToTable("FinancialGoals", table =>
            {
                table.HasCheckConstraint("CK_FinancialGoals_DateOfEnd", "DATE(DateOfEnd) > DATE(DateOfStart)");

                table.HasCheckConstraint("CK_FinancialGoals_Sum", "Sum > 0");

                table.HasCheckConstraint("CK_FinancialGoals_Status", "Status IN ('InProcess'," +
                    " 'Achieved', 'Canceled', 'Paused')");

                table.HasCheckConstraint("CK_FinancialGoals_SyncState", "SyncState IN ('Synchronized'," +
                    " 'Created', 'Updated', 'Deleted')");
            });

            builder.HasKey(u => u.Id);

            builder.Property(u => u.ServerId)
                .IsRequired(false);

            builder.Property(u => u.FamilyMemberId)
                .IsRequired();

            builder.Property(u => u.ServerFamilyMemberId)
                .IsRequired();

            builder.Property(u => u.AccountId)
                .IsRequired();

            builder.Property(u => u.ServerAccountId)
                .IsRequired(false);

            builder.Property(u => u.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(u => u.DateOfStart)
                .IsRequired()
                .HasDefaultValueSql("DATE('now', 'localtime')");

            builder.Property(u => u.DateOfEnd)
                .IsRequired();

            builder.Property(u => u.Sum)
                .IsRequired()
                .HasColumnType("NUMERIC");

            builder.Property(u => u.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(u => u.Description)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(u => u.SyncState)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(u => u.CreatedAt)
                .IsRequired();

            builder.Property(u => u.UpdatedAt)
                .IsRequired();

            builder.HasOne(u => u.Account)
                .WithOne(a => a.FinancialGoal)
                .HasForeignKey<FinancialGoal>(a => a.AccountId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.FamilyMemberId);

            builder.HasIndex(x => new { x.FamilyMemberId, x.Id });

            builder.HasIndex(x => new { x.FamilyMemberId, x.SyncState });
        }
    }
}

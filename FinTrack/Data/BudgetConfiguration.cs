using FinTrack.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinTrack.Data
{
    public class BudgetConfiguration : IEntityTypeConfiguration<Budget>
    {
        public void Configure(EntityTypeBuilder<Budget> builder)
        {
            builder.ToTable("Budgets", table =>
            {
                table.HasCheckConstraint("CK_Budgets_EndOfPeriod", "EndOfPeriod > StartOfPeriod");

                table.HasCheckConstraint("CK_Budgets_AccountOrCategory", "(AccountId IS NOT NULL OR CategoryId IS NOT NULL)");

                table.HasCheckConstraint("CK_Budgets_Limit", "LimitAmount > 0");

                table.HasCheckConstraint("CK_Budgets_SyncState", "SyncState IN ('Synchronized'," +
                    " 'Created', 'Updated', 'Deleted')");

            });

            builder.HasKey(u => u.Id);

            builder.Property(u => u.ServerId)
                .IsRequired(false);

            builder.Property(u => u.FamilyMemberId)
                .IsRequired();

            builder.Property(u => u.ServerFamilyMemberId)
                .IsRequired();

            builder.Property(u => u.CategoryId)
                .IsRequired(false);

            builder.Property(u => u.ServerCategoryId)
                .IsRequired(false);

            builder.Property(u => u.AccountId)
                .IsRequired(false);

            builder.Property(u => u.ServerAccountId)
                .IsRequired(false);

            builder.Property(u => u.StartOfPeriod)
                .IsRequired()
                .HasDefaultValueSql("DATE('now', 'localtime')");

            builder.Property(u => u.EndOfPeriod)
                .IsRequired();

            builder.Property(u => u.LimitAmount)
                .IsRequired()
                .HasColumnType("NUMERIC");

            builder.Property(u => u.SyncState)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(u => u.CreatedAt)
                .IsRequired();

            builder.Property(u => u.UpdatedAt)
                .IsRequired();

            builder.HasIndex(x => x.FamilyMemberId);

            builder.HasIndex(x => new { x.FamilyMemberId, x.Id });

            builder.HasIndex(x => new { x.FamilyMemberId, x.SyncState });
        }
    }
}

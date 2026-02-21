using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServerFinTrack.Models;

namespace ServerFinTrack.Data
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

            });

            builder.HasKey(u => u.Id);

            builder.Property(u => u.StartOfPeriod)
                    .IsRequired()
                    .HasDefaultValueSql("GETDATE()");

            builder.Property(u => u.EndOfPeriod)
                    .IsRequired();

            builder.Property(u => u.LimitAmount)
                .IsRequired()
                .HasColumnType("decimal(18,2)");
        }
    }
}

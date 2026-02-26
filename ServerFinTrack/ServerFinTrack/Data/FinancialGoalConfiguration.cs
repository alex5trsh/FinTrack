using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServerFinTrack.Models;

namespace ServerFinTrack.Data
{
    public class FinancialGoalConfiguration: IEntityTypeConfiguration<FinancialGoal>
    {
        public void Configure(EntityTypeBuilder<FinancialGoal> builder)
        {
            builder.ToTable("FinancialGoals", table =>
            {
                table.HasCheckConstraint("CK_FinancialGoals_DateOfEnd", "DateOfEnd > DateOfStart");

                table.HasCheckConstraint("CK_FinancialGoals_Sum", "Sum > 0");

                table.HasCheckConstraint("CK_FinancialGoals_Status", "Status IN (N'В_процессе'," +
                    " N'Достигнуто', N'Отменено', N'Приостановлено')");
            });

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Name)
                    .IsRequired()
                    .HasMaxLength(50);

            builder.Property(u => u.DateOfStart)
                    .IsRequired()
                    .HasDefaultValueSql("GETDATE()");

            builder.Property(u => u.DateOfEnd)
                    .IsRequired();

            builder.Property(u => u.Sum)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(u => u.Status)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20)
                .IsUnicode();

            builder.Property(u => u.Description)
                .HasMaxLength(500);

            builder.HasOne(u => u.Account)
                .WithOne(a => a.FinancialGoal)
                .HasForeignKey<FinancialGoal>(a => a.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

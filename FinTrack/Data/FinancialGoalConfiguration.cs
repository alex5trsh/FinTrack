using FinTrack.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Data
{
    public class FinancialGoalConfiguration: IEntityTypeConfiguration<FinancialGoal>
    {
        public void Configure(EntityTypeBuilder<FinancialGoal> builder)
        {
            builder.ToTable("FinancialGoals", table =>
            {
                table.HasCheckConstraint("CK_FinancialGoals_DateOfEnd", "DATE(DateOfEnd) >DATE(DateOfStart)");

                table.HasCheckConstraint("CK_FinancialGoals_Sum", "Sum >0");

                table.HasCheckConstraint("CK_FinancialGoals_Status", "Status IN ('В_процессе'," +
                    " 'Достигнуто', 'Отменено', 'Приостановлено')");

                table.HasCheckConstraint("CK_FinancialGoals_SyncState", "SyncState IN ('Синхронизировано'," +
                    " 'Добавлено', 'Обновлено', 'Удалено')");
            });

            builder.HasKey(u => u.Id);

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
                .HasMaxLength(500);

            builder.Property(u => u.SyncState)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.HasOne(u => u.Account)
                .WithOne(a => a.FinancialGoal)
                .HasForeignKey<FinancialGoal>(a => a.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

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
    public class BudgetConfiguration: IEntityTypeConfiguration<Budget>
    {
        public void Configure(EntityTypeBuilder<Budget> builder)
        {
            builder.ToTable("Budgets", table =>
            {
                table.HasCheckConstraint("CK_Budgets_EndOfPeriod", "EndOfPeriod > StartOfPeriod");

                table.HasCheckConstraint("CK_Budgets_AccountOrCategory", "(AccountId IS NOT NULL OR CategoryId IS NOT NULL)");

                table.HasCheckConstraint("CK_Budgets_Limit", "LimitAmount > 0");

                table.HasCheckConstraint("CK_Budgets_SyncState", "SyncState IN ('Синхронизировано'," +
                    " 'Добавлено', 'Обновлено', 'Удалено')");

            });

            builder.HasKey(u => u.Id);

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
        }
    }
}

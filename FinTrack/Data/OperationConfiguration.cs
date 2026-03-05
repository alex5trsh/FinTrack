using FinTrack.Models;
using FinTrack.Models.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Data
{
    public class OperationConfiguration: IEntityTypeConfiguration<Operation>
    {
        public void Configure(EntityTypeBuilder<Operation> builder)
        {
            builder.ToTable("Operations", table =>
            {
                table.HasCheckConstraint("CK_Operations_Type", "Type IN ('Доход'," +
                    " 'Расход', 'Перевод')");

                table.HasCheckConstraint("CK_Operations_AccountRules", @"(Type='Доход' AND AccountFromId IS NULL AND AccountToId IS NOT NULL) OR
                (Type='Расход' AND AccountFromId IS NOT NULL AND AccountToId IS NULL) OR
                (Type='Перевод' AND AccountFromId IS NOT NULL AND AccountToId IS NOT NULL)");

                table.HasCheckConstraint("CK_Operations_Accounts", "AccountFromId <> AccountToId");

                table.HasCheckConstraint("CK_Operations_Sum", "[Sum] >0");

                table.HasCheckConstraint("CK_Operations_SyncState", "SyncState IN ('Синхронизировано'," +
                    " 'Добавлено', 'Обновлено', 'Удалено')");
            });

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Date)
                .IsRequired()
                .HasDefaultValueSql("DATE('now', 'localtime')");

            builder.Property(u => u.Type)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(10);

            builder.Property(u => u.Sum)
                .IsRequired()
                .HasColumnType("NUMERIC");

            builder.Property(u => u.Description)
                .HasMaxLength(500);

            builder.Property(u => u.SyncState)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);
        }
    }
}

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
    public class AccountConfiguration: IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.ToTable("Accounts", table =>
            {
                table.HasCheckConstraint("CK_Accounts_Type", "Type IN ('Наличные'," +
                    " 'Сберегательный_счет', 'Кредитный_счет', 'Вклад', 'Дебетовый_счет', " +
                    "'Накопительный_счет', 'Финансовая_цель')");

                table.HasCheckConstraint("CK_Accounts_CurrentBalance", "CurrentBalance >=0");             

                table.HasCheckConstraint("CK_Accounts_SyncState", "SyncState IN ('Синхронизировано'," +
                    " 'Добавлено', 'Обновлено', 'Удалено')");
            });

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(u => u.Type)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(30);

            builder.Property(u => u.CurrentBalance)
                .IsRequired()
                .HasColumnType("NUMERIC")
                .HasDefaultValue(0);        

            builder.Property(u => u.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(u => u.SyncState)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.HasMany(u => u.OperationsFrom)
                .WithOne(o => o.AccountFrom)
                .HasForeignKey(o => o.AccountFromId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.OperationsTo)
                .WithOne(o => o.AccountTo)
                .HasForeignKey(o => o.AccountToId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.Budgets)
                .WithOne(b => b.Account)
                .HasForeignKey(b => b.AccountId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.Reminders)
                .WithOne(r => r.Account)
                .HasForeignKey(r => r.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

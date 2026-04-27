using FinTrack.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinTrack.Data
{
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.ToTable("Accounts", table =>
            {
                table.HasCheckConstraint("CK_Accounts_Type", "Type IN ('Cash'," +
                    " 'SavingsAccount', 'CreditAccount', 'Deposit', 'DebitAccount', " +
                    "'AccumulateAccount', 'FinancialGoal')");

                table.HasCheckConstraint("CK_Accounts_CurrentBalance", "CurrentBalance >=0");

                table.HasCheckConstraint("CK_Accounts_SyncState", "SyncState IN ('Synchronized'," +
                    " 'Created', 'Updated', 'Deleted')");
            });

            builder.HasKey(u => u.Id);

            builder.Property(u => u.ServerId)
                .IsRequired(false);

            builder.Property(u => u.FamilyMemberId)
                .IsRequired();

            builder.Property(u => u.ServerFamilyMemberId)
                .IsRequired();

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

            builder.Property(u => u.CreatedAt)
                .IsRequired();

            builder.Property(u => u.UpdatedAt)
                .IsRequired();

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

            builder.HasIndex(x => x.FamilyMemberId);

            builder.HasIndex(x => new { x.FamilyMemberId, x.Id });

            builder.HasIndex(x => new { x.FamilyMemberId, x.SyncState });
        }
    }
}

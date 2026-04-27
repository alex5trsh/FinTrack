using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServerFinTrack.Models;

namespace ServerFinTrack.Data
{
    public class AccountConfiguration: IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.ToTable("Accounts", table =>
            {
                table.HasCheckConstraint("CK_Accounts_Type", "Type IN ('Cash'," +
                    " 'SavingsAccount', 'CreditAccount', 'Deposit', 'DebitAccount', " +
                    "'AccumulateAccount', 'FinancialGoal')");

                table.HasCheckConstraint("CK_Accounts_CurrentBalance", "CurrentBalance >=0");
            });

            builder.HasKey(u => u.Id);

            builder.Property(u => u.FamilyMemberId)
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
                .HasColumnType("decimal(18,2)")
                .HasDefaultValue(0);

            builder.Property(u => u.IsActive)
                .IsRequired()
                .HasDefaultValue(true);

            builder.Property(u => u.CreatedAt)
                .IsRequired();

            builder.Property(u => u.UpdatedAt)
                .IsRequired();

            builder.Property(u => u.IsDeleted)
                .IsRequired()
                .HasDefaultValue(false);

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

            builder.HasIndex(x => new { x.FamilyMemberId, x.IsDeleted });
        }
    }
}

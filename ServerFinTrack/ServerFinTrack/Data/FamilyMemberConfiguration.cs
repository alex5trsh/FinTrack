using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServerFinTrack.Models;

namespace ServerFinTrack.Data
{
    public class FamilyMemberConfiguration: IEntityTypeConfiguration<FamilyMember>
    {
        public void Configure(EntityTypeBuilder<FamilyMember> builder)
        {
            builder.ToTable("FamilyMembers");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.UserId)
                .IsRequired();

            builder.Property(u => u.FamilyId)
                .IsRequired();

            builder.Property(u => u.IsAdmin)
                .IsRequired();

            builder.Property(u => u.CreatedAt)
                .IsRequired();

            builder.Property(u => u.UpdatedAt)
                .IsRequired();

            builder.Property(u => u.IsDeleted)
                .IsRequired();

            builder.HasOne(fm => fm.Family)
                .WithMany(f => f.FamilyMembers)
                .HasForeignKey(fm => fm.FamilyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.Accounts)
                .WithOne(a => a.FamilyMember)
                .HasForeignKey(a => a.FamilyMemberId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.Operations)
                .WithOne(o => o.FamilyMember)
                .HasForeignKey(o => o.FamilyMemberId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.FinancialGoals)
                .WithOne(f => f.FamilyMember)
                .HasForeignKey(f => f.FamilyMemberId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.Budgets)
                .WithOne(b => b.FamilyMember)
                .HasForeignKey(b => b.FamilyMemberId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.Reminders)
                .WithOne(r => r.FamilyMember)
                .HasForeignKey(r => r.FamilyMemberId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.UserId);

            builder.HasIndex(x => x.FamilyId);

            builder.HasIndex(x => new { x.UserId, x.IsDeleted });
        }
    }
}

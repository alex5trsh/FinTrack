using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServerFinTrack.Models;

namespace ServerFinTrack.Data
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.ToTable("Users");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(x => x.Email)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            builder.Property(u => u.IsEmailConfirmed)
               .IsRequired()
               .HasDefaultValue(false);

            builder.Property(u => u.PasswordHash)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(u => u.CreatedAt)
               .IsRequired();

            builder.Property(u => u.UpdatedAt)
                .IsRequired();

            builder.Property(u => u.IsDeleted)
               .IsRequired();

            builder.HasMany(u => u.FamilyMembers)
                .WithOne(c => c.User)
                .HasForeignKey(c => c.FamilyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.Confirmations)
                .WithOne(r => r.User)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(x => new { x.Id, x.IsDeleted });
        }
    }
}

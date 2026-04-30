using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServerFinTrack.Models;

namespace ServerFinTrack.Data
{
    public class FamilyConfiguration : IEntityTypeConfiguration<Family>
    {
        public void Configure(EntityTypeBuilder<Family> builder)
        {
            builder.ToTable("Families");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.CreatedAt)
                .IsRequired();

            builder.Property(u => u.UpdatedAt)
                .IsRequired();

            builder.Property(u => u.IsDeleted)
                .IsRequired();

            builder.HasMany(u => u.FamilyMembers)
                .WithOne(c => c.Family)
                .HasForeignKey(c => c.FamilyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.Categories)
                .WithOne(c => c.Family)
                .HasForeignKey(c => c.FamilyId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => new { x.Id, x.IsDeleted });
        }
    }
}

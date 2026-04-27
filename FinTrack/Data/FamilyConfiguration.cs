using FinTrack.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinTrack.Data
{
    internal class FamilyConfiguration:IEntityTypeConfiguration<Family>
    {
        public void Configure(EntityTypeBuilder<Family> builder)
        {
            builder.ToTable("Families");

            builder.HasKey(u => u.Id);

            builder.Property(u => u.ServerId)
                .IsRequired();

            builder.Property(u => u.LastSync)
                .IsRequired();

            builder.Property(u => u.CreatedAt)
                .IsRequired();

            builder.HasMany(u => u.FamilyMembers)
                   .WithOne(c => c.Family)
                   .HasForeignKey(c => c.FamilyId)
                   .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.Categories)
                    .WithOne(c => c.Family)
                    .HasForeignKey(c => c.FamilyId)
                    .OnDelete(DeleteBehavior.Restrict);          
        }
    }
}

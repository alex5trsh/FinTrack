using FinTrack.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinTrack.Data
{
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories", table =>
            {
                table.HasCheckConstraint("CK_Categories_Type", "Type IN ('Income', 'Expense')");

                table.HasCheckConstraint("CK_Categories_ParentCategoryId", "ParentCategoryId IS NULL OR ParentCategoryId <> Id");

                table.HasCheckConstraint("CK_Categories_SyncState", "SyncState IN ('Synchronized'," +
                    " 'Created', 'Updated', 'Deleted')");
            });

            builder.HasKey(u => u.Id);

            builder.Property(u => u.ServerId)
                .IsRequired(false);

            builder.Property(u => u.FamilyId)
                .IsRequired();

            builder.Property(u => u.ServerFamilyId)
                .IsRequired();

            builder.Property(u => u.ParentCategoryId)
                .IsRequired(false);

            builder.Property(u => u.ServerParentCategoryId)
                .IsRequired(false);

            builder.Property(u => u.Name)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(u => u.Type)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(10);

            builder.Property(u => u.SyncState)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(u => u.CreatedAt)
                .IsRequired();

            builder.Property(u => u.UpdatedAt)
                .IsRequired();

            builder.HasMany(u => u.Subcategories)
                .WithOne(o => o.ParentCategory)
                .HasForeignKey(o => o.ParentCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.Operations)
                .WithOne(o => o.Category)
                .HasForeignKey(o => o.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.Budgets)
                .WithOne(b => b.Category)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasMany(u => u.Reminders)
                .WithOne(r => r.Category)
                .HasForeignKey(r => r.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(x => x.FamilyId);

            builder.HasIndex(x => new { x.FamilyId, x.Id });

            builder.HasIndex(x => new { x.FamilyId, x.SyncState });
        }
    }
}

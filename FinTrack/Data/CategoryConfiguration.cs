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
    public class CategoryConfiguration: IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories", table =>
            {
                table.HasCheckConstraint("CK_Categories_Type", "Type IN ('Доход', 'Расход')");

                table.HasCheckConstraint("CK_Categories_ParentCategoryId", "ParentCategoryId IS NULL OR ParentCategoryId <> Id");

                table.HasCheckConstraint("CK_Categories_SyncState", "SyncState IN ('Синхронизировано'," +
                    " 'Добавлено', 'Обновлено', 'Удалено')");
            });

            builder.HasKey(u => u.Id);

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
        }
    }
}

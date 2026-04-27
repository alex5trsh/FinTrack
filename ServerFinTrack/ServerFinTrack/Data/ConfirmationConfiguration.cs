using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServerFinTrack.Models;

namespace ServerFinTrack.Data
{
    public class ConfirmationConfiguration : IEntityTypeConfiguration<Confirmation>
    {
        public void Configure(EntityTypeBuilder<Confirmation> builder)
        {
            builder.ToTable("Confirmations", table =>
            {
                table.HasCheckConstraint("CK_Confirmations_Type", "Type IN ('EmailConfirmation', 'FamilyInvite', 'PasswordReset')");

                table.HasCheckConstraint("CK_Confirmations_FamilyInvite_FamilyId",
                    "([Type] <> 'FamilyInvite') OR ([FamilyId] IS NOT NULL)");
            });

            builder.HasKey(u => u.Id);

            builder.Property(u => u.UserId)
                .IsRequired();

            builder.Property(x => x.CodeHash)
                .IsRequired()
                .HasMaxLength(256);

            builder.Property(u => u.ExpiresAt)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(u => u.IsUsed)
               .IsRequired()
               .HasDefaultValue(false);          

            builder.Property(u => u.Type)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(u => u.FamilyId)
                .IsRequired(false);

            builder.HasIndex(x => x.CodeHash)
                .IsUnique();

            builder.HasIndex(x => x.UserId);
        }
    }
}

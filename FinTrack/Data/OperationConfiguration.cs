using FinTrack.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FinTrack.Data
{
    public class OperationConfiguration: IEntityTypeConfiguration<Operation>
    {
        public void Configure(EntityTypeBuilder<Operation> builder)
        {
            builder.ToTable("Operations", table =>
            {
                table.HasCheckConstraint("CK_Operations_Type", "Type IN ('Income'," +
                    " 'Expense', 'Transfer')");

                table.HasCheckConstraint("CK_Operations_AccountRules", @"(Type='Income' AND AccountFromId IS NULL AND AccountToId IS NOT NULL) OR
                (Type='Expense' AND AccountFromId IS NOT NULL AND AccountToId IS NULL) OR
                (Type='Transfer' AND AccountFromId IS NOT NULL AND AccountToId IS NOT NULL)");

                table.HasCheckConstraint("CK_Operations_Accounts", "AccountFromId <> AccountToId");

                table.HasCheckConstraint("CK_Operations_Sum", "[Sum] >0");

                table.HasCheckConstraint("CK_Operations_SyncState", "SyncState IN ('Synchronized'," +
                    " 'Created', 'Updated', 'Deleted')");
            });

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Date)
                .IsRequired()
                .HasDefaultValueSql("DATE('now', 'localtime')");

            builder.Property(u => u.Type)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(10);

            builder.Property(u => u.Sum)
                .IsRequired()
                .HasColumnType("NUMERIC");

            builder.Property(u => u.Description)
                .HasMaxLength(500);

            builder.Property(u => u.SyncState)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);
        }
    }
}

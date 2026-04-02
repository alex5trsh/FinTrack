using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServerFinTrack.Models;

namespace ServerFinTrack.Data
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
            });

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Date)
                .IsRequired()
                .HasDefaultValueSql("GETDATE()");

            builder.Property(u => u.Type)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(10)
                .IsUnicode();

            builder.Property(u => u.Sum)
                .IsRequired()
                .HasColumnType("decimal(18,2)");

            builder.Property(u => u.Description)
                .HasMaxLength(500);

            //TODO:оставить?
            builder.HasOne(o => o.AccountFrom)
                .WithMany(a => a.OperationsFrom)
                .HasForeignKey(o => o.AccountFromId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(o => o.AccountTo)
                .WithMany(a => a.OperationsTo)
                .HasForeignKey(o => o.AccountToId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ServerFinTrack.Models;

namespace ServerFinTrack.Data
{
    public class ReminderConfiguration: IEntityTypeConfiguration<Reminder>
    {
        public void Configure(EntityTypeBuilder<Reminder> builder)
        {
            builder.ToTable("Reminders", table =>
            {
                table.HasCheckConstraint("CK_Reminders_Type", "Type IN ('Превышение_лимита'," +
                    " 'Предстоящий_платеж', 'Плановое_списание', 'Накопление', 'Цель_достигнута' )");

                table.HasCheckConstraint("CK_Reminders_AccountOrCategory", "(AccountId IS NOT NULL OR CategoryId IS NOT NULL)");
                //TODO:убрать равно
                table.HasCheckConstraint("CK_Reminders_Time", "[Time] >= CAST('06:00' AS time) AND [Time] <= CAST('23:00' AS  time)");

            });

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Type)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);

            builder.Property(u => u.Text)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.Date)
                .IsRequired();

            builder.Property(u => u.Time)
                .IsRequired()
                .HasColumnType("time");

            builder.Property(u => u.IsComplete)
                .IsRequired()
                .HasDefaultValue(false);
        }
    
    }
}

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
                table.HasCheckConstraint("CK_Reminders_Time", "time(Time) >= time('06:00') AND time(Time) <='23:00'");

                table.HasCheckConstraint("CK_Reminders_SyncState", "SyncState IN ('Synchronized'," +
                    " 'Created', 'Updated', 'Deleted')");

            });

            builder.HasKey(u => u.Id);

            builder.Property(u => u.Type)
                .IsRequired()
                .HasConversion<string>();

            builder.Property(u => u.Text)
                .IsRequired()
                .HasMaxLength(100);

            builder.Property(u => u.Date)
                .IsRequired();

            builder.Property(u => u.Time)
                .HasConversion(v => v.ToString(@"hh\:mm"),
                v => TimeSpan.Parse(v))
                .IsRequired();

            builder.Property(u => u.IsComplete)
                .IsRequired()
                .HasDefaultValue(false);

            builder.Property(u => u.SyncState)
                .IsRequired()
                .HasConversion<string>()
                .HasMaxLength(20);
        }
    
    }
}

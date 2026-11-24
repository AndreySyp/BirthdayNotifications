using BirthdayNotifications.Data.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace BirthdayNotifications.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<ChatSetting> ChatSettings => Set<ChatSetting>();
    public DbSet<DefaultReminderRule> DefaultReminderRules => Set<DefaultReminderRule>();
    public DbSet<Person> People => Set<Person>();
    public DbSet<ReminderRule> ReminderRules => Set<ReminderRule>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Person>(
            entity =>
            {
                entity.ToTable("people");

                entity.HasKey(e => e.Id);

                entity.HasIndex(e => e.ChatId).HasDatabaseName("ix_people_chat_id");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.ChatId).HasColumnName("chat_id").IsRequired();

                entity.Property(e => e.Name).HasColumnName("name").IsRequired().HasMaxLength(200);

                entity.Property(e => e.BirthDate).HasColumnName("birth_date").IsRequired();

                entity.Property(e => e.Description).HasColumnName("description").HasMaxLength(2000);

                entity.HasMany(e => e.ReminderRules)
                    .WithOne(r => r.Person)
                    .HasForeignKey(r => r.PersonId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

        modelBuilder.Entity<ReminderRule>(
            entity =>
            {
                entity.ToTable("reminder_rules");

                entity.HasKey(e => e.Id);

                entity.ToTable(t => t.HasCheckConstraint("ck_rules_days_before_non_negative", "days_before >= 0"));

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.PersonId).HasColumnName("person_id").IsRequired();

                entity.Property(e => e.DaysBefore).HasColumnName("days_before").IsRequired();

                entity.Property(e => e.TimeOfDay).HasColumnName("time_of_day").IsRequired();

                entity.Property(e => e.IsActive).HasColumnName("is_active").IsRequired().HasDefaultValue(true);

                entity.HasOne(e => e.Person)
                    .WithMany(p => p.ReminderRules)
                    .HasForeignKey(e => e.PersonId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

        modelBuilder.Entity<ChatSetting>(
            entity =>
            {
                entity.ToTable("chat_settings");

                entity.HasKey(e => e.ChatId);

                entity.Property(e => e.ChatId).HasColumnName("chat_id");

                entity.Property(e => e.TimeZoneId).HasColumnName("time_zone_id").IsRequired();
            });

        modelBuilder.Entity<DefaultReminderRule>(
            entity =>
            {
                entity.ToTable("default_reminder_rules");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.ChatId).HasColumnName("chat_id").IsRequired();

                entity.Property(e => e.DaysBefore).HasColumnName("days_before").IsRequired();

                entity.Property(e => e.TimeOfDay).HasColumnName("time_of_day").IsRequired();
            });
    }
}

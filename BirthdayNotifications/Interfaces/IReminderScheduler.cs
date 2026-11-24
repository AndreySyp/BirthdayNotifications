using BirthdayNotifications.Data.Models.Entities;

namespace BirthdayNotifications.Interfaces;

public interface IReminderScheduler
{
    Task ReschedulePersonRemindersAsync(Person person, string timeZoneId, CancellationToken ct = default);

    Task SchedulePersonRemindersAsync(Person person, string timeZoneId, CancellationToken ct = default);

    Task UnSchedulePersonRemindersAsync(int personId, CancellationToken ct = default);

    Task UnScheduleRuleAsync(int personId, int ruleId, CancellationToken ct = default);
}

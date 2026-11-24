namespace BirthdayNotifications.Data.Models.Entities;

public class DefaultReminderRule
{
    public int Id { get; set; }

    public long ChatId { get; set; }

    public int DaysBefore { get; set; }

    public TimeOnly TimeOfDay { get; set; }
}

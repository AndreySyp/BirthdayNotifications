namespace BirthdayNotifications.Data.Models.Entities;

public class ReminderRule
{
    public int Id { get; set; }

    public int PersonId { get; set; }

    public int DaysBefore { get; set; }

    public bool IsActive { get; set; } = true;

    public TimeOnly TimeOfDay { get; set; }

    public Person Person { get; set; } = null!;
}

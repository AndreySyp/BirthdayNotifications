namespace BirthdayNotifications.Data.Models.Entities;

public class Person
{
    public int Id { get; set; }

    public long ChatId { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateOnly BirthDate { get; set; }

    public ICollection<ReminderRule> ReminderRules { get; set; } = [];
}

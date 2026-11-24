namespace BirthdayNotifications.Data.Models.Entities;

public class ChatSetting
{
    public long ChatId { get; set; }

    public string TimeZoneId { get; set; } = "UTC";
}

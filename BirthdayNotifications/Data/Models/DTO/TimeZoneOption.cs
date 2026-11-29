using BirthdayNotifications.Helpers;

namespace BirthdayNotifications.Data.Models.DTO;

public class TimeZoneOption
{
    public string City { get; set; } = string.Empty;

    public string Flag { get; set; } = string.Empty;

    public string IanaId { get; set; } = string.Empty;

    public string DisplayName
    {
        get
        {
            var tz = TimeZoneHelper.GetTimeZoneInfo(IanaId);
            var offset = tz.GetUtcOffset(DateTime.UtcNow);
            var sign = offset.TotalMinutes < 0 ? "-" : "+";
            var absOffset = offset.Duration();

            return $"{Flag} {City} (UTC{sign}{absOffset.Hours:D2}:{absOffset.Minutes:D2})";
        }
    }
}
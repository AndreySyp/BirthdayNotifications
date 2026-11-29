using System.Globalization;
using System.Text.RegularExpressions;

namespace BirthdayNotifications.Helpers;

public static class TimeZoneHelper
{
    public static TimeZoneInfo GetTimeZoneInfo(string tzString)
    {
        if (string.IsNullOrWhiteSpace(tzString))
        {
            return TimeZoneInfo.Utc;
        }

        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(tzString);
        }
        catch
        {
        }

        try
        {
            var cleaned = tzString.ToUpperInvariant()
                .Replace("UTC", string.Empty)
                .Replace("GMT", string.Empty)
                .Trim();

            if (string.IsNullOrEmpty(cleaned))
            {
                return TimeZoneInfo.Utc;
            }

            var sign = 1;
            if (cleaned.StartsWith('-'))
            {
                sign = -1;
                cleaned = cleaned[1..];
            }
            else if (cleaned.StartsWith('+'))
            {
                cleaned = cleaned[1..];
            }

            cleaned = cleaned.Replace('.', ':');

            if (Regex.IsMatch(cleaned, @"^\d{1,2}$"))
            {
                cleaned = $"{int.Parse(cleaned):D2}:00";
            }

            if (Regex.IsMatch(cleaned, @"^\d:\d{2}$"))
            {
                cleaned = "0" + cleaned;
            }

            if (!TimeSpan.TryParseExact(
                cleaned,
                @"hh\:mm",
                CultureInfo.InvariantCulture,
                out var parsedOffset))
            {
                return TimeZoneInfo.Utc;
            }

            var offset = parsedOffset * sign;

            return offset.Duration() > TimeSpan.FromHours(14)
                ? TimeZoneInfo.Utc
                : TimeZoneInfo.CreateCustomTimeZone(
                tzString,
                offset,
                $"UTC{(offset < TimeSpan.Zero ? "-" : "+")}{offset.Duration():hh\\:mm}",
                $"UTC{(offset < TimeSpan.Zero ? "-" : "+")}{offset.Duration():hh\\:mm}");
        }
        catch
        {
            return TimeZoneInfo.Utc;
        }
    }
}

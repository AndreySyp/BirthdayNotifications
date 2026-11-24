namespace BirthdayNotifications.Helpers;

public static class BirthdayHelper
{
    public static bool IsTodayTheRightDay(DateOnly birthDate, int daysBefore, DateTime localNow)
    {
        var today = DateOnly.FromDateTime(localNow);
        var target = today.AddDays(daysBefore);

        var day = birthDate.Day;
        var month = birthDate.Month;

        if (month == 2 && day == 29 && !DateTime.IsLeapYear(target.Year))
        {
            day = 28;
        }

        return new DateOnly(target.Year, month, day) == target;
    }
}

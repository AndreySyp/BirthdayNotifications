using BirthdayNotifications.Helpers;
using BirthdayNotifications.Interfaces;
using Quartz;

namespace BirthdayNotifications.Jobs;

[DisallowConcurrentExecution]
public class BirthdayReminderJob(IPersonRepository personRepository, IBotService botService) : IJob
{
    private readonly IBotService _botService = botService;
    private readonly IPersonRepository _personRepository = personRepository;

    public async ValueTask Execute(IJobExecutionContext context, CancellationToken ct = default)
    {
        var personId = context.MergedJobDataMap.GetInt("PersonId");
        var ruleId = context.MergedJobDataMap.GetInt("RuleId");

        var person = await _personRepository.GetByIdAsync(personId, ct);
        if (person is null)
        {
            return;
        }

        var rule = person.ReminderRules.FirstOrDefault(x => x.Id == ruleId);
        if (rule is null || !rule.IsActive)
        {
            return;
        }

        var tzString = await _personRepository.GetChatTimeZoneAsync(person.ChatId, ct);
        TimeZoneInfo userTz;
        try
        {
            userTz = TimeZoneInfo.FindSystemTimeZoneById(tzString);
        }
        catch
        {
            userTz = TimeZoneInfo.Utc;
        }

        var localNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, userTz);

        if (!BirthdayHelper.IsTodayTheRightDay(person.BirthDate, rule.DaysBefore, localNow))
        {
            return;
        }

        var today = DateOnly.FromDateTime(localNow);
        var target = today.AddDays(rule.DaysBefore);

        var age = target.Year - person.BirthDate.Year;
        var when = rule.DaysBefore == 0 ? "сегодня" : (rule.DaysBefore == 1 ? "завтра" : $"через {rule.DaysBefore} дн.");
        var msg = $"🎂 Напоминание {when}: {person.Name} ({age})\n" +
            (string.IsNullOrEmpty(person.Description) ? string.Empty : $"📝 {person.Description}");

        await _botService.SendMessageAsync(person.ChatId, msg, ct);
    }
}

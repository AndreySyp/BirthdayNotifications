using BirthdayNotifications.Helpers;
using BirthdayNotifications.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Quartz;

namespace BirthdayNotifications.Services;

public class SchedulerBootstrapHostedService(
    IServiceScopeFactory scopeFactory,
    IReminderScheduler reminderScheduler,
    ISchedulerFactory schedulerFactory,
    ILogger<SchedulerBootstrapHostedService> logger) : IHostedService
{
    private readonly ILogger<SchedulerBootstrapHostedService> _logger = logger;
    private readonly IReminderScheduler _reminderScheduler = reminderScheduler;
    private readonly ISchedulerFactory _schedulerFactory = schedulerFactory;
    private readonly IServiceScopeFactory _scopeFactory = scopeFactory;

    public async Task StartAsync(CancellationToken ct)
    {
        _logger.LogInformation("Initiating the restoration of reminder triggers from the database...");

        using var scope = _scopeFactory.CreateScope();
        var personRepository = scope.ServiceProvider.GetRequiredService<IPersonRepository>();

        try
        {
            var people = await personRepository.GetAllAsync(ct);
            var quartzScheduler = await _schedulerFactory.GetScheduler(ct);

            var chatTimeZones = new Dictionary<long, string>();
            var restoredTriggersCount = 0;

            foreach(var person in people)
            {
                if(!chatTimeZones.TryGetValue(person.ChatId, out var timeZoneId))
                {
                    timeZoneId = await personRepository.GetChatTimeZoneAsync(person.ChatId, ct);
                    chatTimeZones[person.ChatId] = timeZoneId;
                }

                await _reminderScheduler.SchedulePersonRemindersAsync(person, timeZoneId, ct);
                restoredTriggersCount += person.ReminderRules.Count(x => x.IsActive);

                TimeZoneInfo userTz;
                try
                {
                    userTz = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
                } catch
                {
                    userTz = TimeZoneInfo.Utc;
                }

                var localNow = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, userTz);
                var nowTime = TimeOnly.FromDateTime(localNow);

                foreach(var rule in person.ReminderRules.Where(x => x.IsActive))
                {
                    if(BirthdayHelper.IsTodayTheRightDay(person.BirthDate, rule.DaysBefore, localNow) && nowTime > rule.TimeOfDay)
                    {
                        var jobKey = new JobKey($"reminder-{person.Id}-{rule.Id}");
                        if(await quartzScheduler.Exists(jobKey, ct))
                        {
                            _logger.LogInformation(
                                "A missed notification for {Name} has been detected. Triggering a forced launch.",
                                person.Name);
                            await quartzScheduler.TriggerJob(jobKey, ct);
                        }
                    }
                }
            }

            _logger.LogInformation(
                "Recovery complete. People checked: {PeopleCount}. Triggers created: {TriggersCount}.",
                people.Count(),
                restoredTriggersCount);
        }
        catch(Exception ex)
        {
            _logger.LogCritical(ex, "Critical error while reading the database during trigger restoration!");
        }
    }

    public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
}

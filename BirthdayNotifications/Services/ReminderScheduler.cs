using BirthdayNotifications.Data.Models.Entities;
using BirthdayNotifications.Interfaces;
using Quartz;

namespace BirthdayNotifications.Services;

public class ReminderScheduler(ISchedulerFactory schedulerFactory) : IReminderScheduler
{
    private readonly ISchedulerFactory _schedulerFactory = schedulerFactory;

    public async Task ReschedulePersonRemindersAsync(Person person, string timeZoneId, CancellationToken ct = default)
    {
        await UnSchedulePersonRemindersAsync(person.Id, ct);
        await SchedulePersonRemindersAsync(person, timeZoneId, ct);
    }

    public async Task SchedulePersonRemindersAsync(Person person, string timeZoneId, CancellationToken ct = default)
    {
        var scheduler = await _schedulerFactory.GetScheduler(ct);

        TimeZoneInfo userTimeZone;
        try
        {
            userTimeZone = TimeZoneInfo.FindSystemTimeZoneById(timeZoneId);
        }
        catch
        {
            userTimeZone = TimeZoneInfo.Utc;
        }

        foreach (var rule in person.ReminderRules.Where(x => x.IsActive))
        {
            var jobKey = new JobKey($"reminder-{person.Id}-{rule.Id}");
            if (await scheduler.Exists(jobKey, ct))
            {
                continue;
            }

            var job = JobBuilder.Create<Jobs.BirthdayReminderJob>()
                .WithIdentity(jobKey)
                .UsingJobData("PersonId", person.Id)
                .UsingJobData("RuleId", rule.Id)
                .Build();

            var cron = $"0 {rule.TimeOfDay.Minute} {rule.TimeOfDay.Hour} * * ?";
            var trigger = TriggerBuilder.Create()
                .WithIdentity($"trigger-{person.Id}-{rule.Id}")
                .WithCronSchedule(cron, x => x.InTimeZone(userTimeZone))
                .Build();

            await scheduler.ScheduleJob(job, trigger, cancellationToken: ct);
        }
    }

    public async Task UnSchedulePersonRemindersAsync(int personId, CancellationToken ct = default)
    {
        var scheduler = await _schedulerFactory.GetScheduler(ct);
        var groupMatcher = GroupMatcher<JobKey>.AnyGroup();
        var jobKeys = await scheduler.GetJobKeys(groupMatcher, ct);

        foreach (var key in jobKeys.Where(x => x.Name.StartsWith($"reminder-{personId}-")))
        {
            await scheduler.DeleteJob(key, ct);
        }
    }

    public async Task UnScheduleRuleAsync(int personId, int ruleId, CancellationToken ct = default)
    {
        var scheduler = await _schedulerFactory.GetScheduler(ct);
        await scheduler.DeleteJob(new JobKey($"reminder-{personId}-{ruleId}"), ct);
    }
}

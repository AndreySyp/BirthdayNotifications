namespace BirthdayNotifications.Data.Models.Constants;

public enum UserStep
{
    None,

    AwaitingName,
    AwaitingBirthDate,
    AwaitingDescription,

    AwaitingEditName,
    AwaitingEditBirthDate,
    AwaitingEditDescription,

    AwaitingRuleDays,
    AwaitingRuleTime,

    AwaitingDefaultRuleDays,
    AwaitingDefaultRuleTime,

    AwaitingCustomUtc
}

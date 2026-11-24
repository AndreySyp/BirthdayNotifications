using BirthdayNotifications.Data.Models.Entities;

namespace BirthdayNotifications.Interfaces;

public interface IReminderRuleRepository
{
    #region Rule
    Task<ReminderRule?> GetByIdAsync(int id, CancellationToken ct);

    Task UpdateAsync(ReminderRule rule, CancellationToken ct);

    Task DeleteAsync(int id, CancellationToken ct);

    #endregion Rule

    #region Default Rule
    Task<IEnumerable<DefaultReminderRule>> GetDefaultRulesAsync(long chatId, CancellationToken ct);

    Task AddDefaultRuleAsync(DefaultReminderRule rule, CancellationToken ct);

    Task DeleteDefaultRuleAsync(int ruleId, CancellationToken ct);
    #endregion Default Rule
}

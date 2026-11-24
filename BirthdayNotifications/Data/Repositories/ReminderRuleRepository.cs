using BirthdayNotifications.Data.Models.Entities;
using BirthdayNotifications.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BirthdayNotifications.Data.Repositories;

public class ReminderRuleRepository(AppDbContext context) : IReminderRuleRepository
{
    readonly AppDbContext _context = context;

    #region Rule
    public async Task<ReminderRule?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await _context.ReminderRules
            .Include(x => x.Person)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task UpdateAsync(ReminderRule rule, CancellationToken ct)
    {
        _context.ReminderRules.Update(rule);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var rule = await _context.ReminderRules.FindAsync([id], ct);
        if (rule is not null)
        {
            _context.ReminderRules.Remove(rule);
            await _context.SaveChangesAsync(ct);
        }
    }
    #endregion Rule

    #region DefaultRule
    public async Task<IEnumerable<DefaultReminderRule>> GetDefaultRulesAsync(long chatId, CancellationToken ct)
    {
        return await _context.DefaultReminderRules
            .AsNoTracking()
            .Where(x => x.ChatId == chatId)
            .ToListAsync(ct);
    }

    public async Task AddDefaultRuleAsync(DefaultReminderRule rule, CancellationToken ct)
    {
        _context.DefaultReminderRules.Add(rule);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteDefaultRuleAsync(int ruleId, CancellationToken ct)
    {
        await _context.DefaultReminderRules
            .Where(x => x.Id == ruleId)
            .ExecuteDeleteAsync(ct);
    }
    #endregion Default Rule
}

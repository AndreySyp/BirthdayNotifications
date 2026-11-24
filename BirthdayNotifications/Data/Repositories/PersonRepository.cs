using BirthdayNotifications.Data.Models.DTO;
using BirthdayNotifications.Data.Models.Entities;
using BirthdayNotifications.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BirthdayNotifications.Data.Repositories;

public class PersonRepository(AppDbContext context) : IPersonRepository
{
    private readonly AppDbContext _context = context;

    #region User
    public async Task<IEnumerable<Person>> GetAllAsync(CancellationToken ct)
    {
        return await _context.People
            .Include(x => x.ReminderRules)
            .AsNoTracking()
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<Person>> GetByChatIdAsync(long chatId, CancellationToken ct)
    {
        return await _context.People
            .Include(x => x.ReminderRules)
            .AsNoTracking()
            .Where(x => x.ChatId == chatId)
            .ToListAsync(ct);
    }

    public async Task<Person?> GetByIdAndChatIdAsync(int id, long chatId, CancellationToken ct)
    {
        return await _context.People
            .Include(x => x.ReminderRules)
            .FirstOrDefaultAsync(x => x.Id == id && x.ChatId == chatId, ct);
    }

    public async Task<Person?> GetByIdAsync(int id, CancellationToken ct)
    {
        return await _context.People
            .Include(x => x.ReminderRules)
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<PagedResult<Person>> GetPagedByChatIdAsync(
        long chatId,
        int page,
        int pageSize,
        CancellationToken ct)
    {
        var query = _context.People
            .AsNoTracking()
            .Where(x => x.ChatId == chatId);

        return new PagedResult<Person>
        {
            Items = await query.OrderBy(x => x.Name).Skip(page * pageSize).Take(pageSize).ToListAsync(ct),
            Page = page,
            PageSize = pageSize,
            TotalCount = await query.CountAsync(ct),
        };
    }

    public async Task AddAsync(Person person, CancellationToken ct)
    {
        _context.People.Add(person);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Person person, CancellationToken ct)
    {
        _context.People.Update(person);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var person = await _context.People.FindAsync([id], ct);
        if (person is not null)
        {
            _context.People.Remove(person);
            await _context.SaveChangesAsync(ct);
        }
    }
    #endregion User

    #region Setting
    public async Task<string> GetChatTimeZoneAsync(long chatId, CancellationToken ct)
    {
        var setting = await _context.ChatSettings
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.ChatId == chatId, ct);

        return setting?.TimeZoneId ?? "UTC";
    }

    public async Task SetChatTimeZoneAsync(long chatId, string timeZoneId, CancellationToken ct)
    {
        var setting = await _context.ChatSettings.FirstOrDefaultAsync(x => x.ChatId == chatId, ct);

        if (setting is null)
        {
            setting = new ChatSetting
            {
                ChatId = chatId,
                TimeZoneId = timeZoneId
            };
            _context.ChatSettings.Add(setting);
        }
        else
        {
            setting.TimeZoneId = timeZoneId;
        }

        await _context.SaveChangesAsync(ct);
    }
    #endregion Setting
}

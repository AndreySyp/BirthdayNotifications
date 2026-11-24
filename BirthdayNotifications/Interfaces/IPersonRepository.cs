using BirthdayNotifications.Data.Models.DTO;
using BirthdayNotifications.Data.Models.Entities;

namespace BirthdayNotifications.Interfaces;

public interface IPersonRepository
{
    #region User
    Task<IEnumerable<Person>> GetAllAsync(CancellationToken ct);

    Task<IEnumerable<Person>> GetByChatIdAsync(long chatId, CancellationToken ct);

    Task<Person?> GetByIdAndChatIdAsync(int id, long chatId, CancellationToken ct);

    Task<Person?> GetByIdAsync(int id, CancellationToken ct);

    Task<PagedResult<Person>> GetPagedByChatIdAsync(
        long chatId,
        int page,
        int pageSize,
        CancellationToken ct);

    Task AddAsync(Person person, CancellationToken ct);

    Task UpdateAsync(Person person, CancellationToken ct);

    Task DeleteAsync(int id, CancellationToken ct);
    #endregion User

    #region Setting
    Task<string> GetChatTimeZoneAsync(long chatId, CancellationToken ct);

    Task SetChatTimeZoneAsync(long chatId, string timeZoneId, CancellationToken ct);
    #endregion Setting
}

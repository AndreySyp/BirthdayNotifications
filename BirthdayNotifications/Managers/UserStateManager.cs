using BirthdayNotifications.Data.Models.Fsm;
using System.Collections.Concurrent;

namespace BirthdayNotifications.Managers;

public class UserStateManager
{
    private readonly ConcurrentDictionary<long, UserState> _states = new();

    public UserState GetOrCreate(long chatId) => _states.GetOrAdd(chatId, _ => new UserState());

    public void Reset(long chatId) => _states.TryRemove(chatId, out _);
}

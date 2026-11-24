namespace BirthdayNotifications.Interfaces;

public interface IBotService
{
    Task SendMessageAsync(long chatId, string message, CancellationToken ct = default);

    Task StartAsync(CancellationToken cancellationToken);
}

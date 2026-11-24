using BirthdayNotifications.Interfaces;
using Microsoft.Extensions.Hosting;

namespace BirthdayNotifications.Services;

public class BotHostedService(IBotService botService) : IHostedService
{
    private readonly IBotService _botService = botService;

    public Task StartAsync(CancellationToken cancellationToken) => _botService.StartAsync(cancellationToken);

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}

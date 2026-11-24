using BirthdayNotifications.Data.Models.Constants;
using BirthdayNotifications.Interfaces;
using BirthdayNotifications.Services.Telegram;
using Microsoft.Extensions.Configuration;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace BirthdayNotifications.Services;

public class BotService(IConfiguration configuration, UpdateRouter updateRouter) : IBotService
{
    private readonly ITelegramBotClient _botClient = new TelegramBotClient(configuration["BotToken"]!);
    private readonly UpdateRouter _updateRouter = updateRouter;

    public async Task SendMessageAsync(long chatId, string message, CancellationToken ct = default)
    { 
        await _botClient.SendMessage(chatId, message, cancellationToken: ct); 
    }

    public async Task StartAsync(CancellationToken ct)
    {
        await _botClient.SetChatMenuButton(null, new MenuButtonCommands(), ct);
        await _botClient.SetMyCommands(
            [ 
                new BotCommand { Command = BotCommands.Start.TrimStart('/'), Description = "Главное меню" },
                new BotCommand { Command = BotCommands.Add.TrimStart('/'), Description = "Добавить человека"},
                //new BotCommand { Command = BotCommands.List.TrimStart('/'), Description = "Мои контакты" },
                new BotCommand { Command = BotCommands.TimeZone.TrimStart('/'), Description = "Настроить часовой пояс" },
            ], cancellationToken: ct);
        _botClient.StartReceiving(_updateRouter, cancellationToken: ct);
    }
}

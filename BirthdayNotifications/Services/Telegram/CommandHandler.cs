using BirthdayNotifications.Data.Models.Constants;
using Telegram.Bot;

namespace BirthdayNotifications.Services.Telegram;

public static class CommandHandler
{
    public static async Task HandleCommandAsync(
        ITelegramBotClient botClient,
        long chatId,
        string text,
        CancellationToken ct)
    {
        switch (text.ToLower())
        {
            case BotCommands.Start:
            case BotCommands.Help:
                await botClient.SendMessage(
                    chatId,
                    "👋 Главное меню. Выберите действие:",
                    replyMarkup: MenuBuilder.GetMainMenu(),
                    cancellationToken: ct);
                break;
            case BotCommands.Add:
                await botClient.SendMessage(
                    chatId,
                    "Введите имя человека:",
                    replyMarkup: MenuBuilder.GetCancelKeyboard(),
                    cancellationToken: ct);
                break;
            case BotCommands.TimeZone:
                await botClient.SendMessage(
                    chatId,
                    "Выберите ваш часовой пояс:",
                    replyMarkup: MenuBuilder.GetTimeZoneMenu(),
                    cancellationToken: ct);
                break;
        }
    }
}

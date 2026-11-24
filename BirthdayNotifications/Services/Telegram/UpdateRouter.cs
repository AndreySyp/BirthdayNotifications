using BirthdayNotifications.Data.Models.Constants;
using BirthdayNotifications.Managers;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace BirthdayNotifications.Services.Telegram;

public class UpdateRouter(
    ILogger<UpdateRouter> logger,
    CallbackHandler callbackHandler,
    FsmHandler fsmHandler,
    UserStateManager stateManager) : IUpdateHandler
{
    private readonly CallbackHandler _callbackHandler = callbackHandler;
    private readonly FsmHandler _fsmHandler = fsmHandler;
    private readonly ILogger<UpdateRouter> _logger = logger;
    private readonly UserStateManager _stateManager = stateManager;

    public Task HandleErrorAsync(
        ITelegramBotClient botClient,
        Exception exception,
        HandleErrorSource source,
        CancellationToken cancellationToken)
    {
        _logger.LogError(exception, "Telegram API Error");
        return Task.CompletedTask;
    }

    public async Task HandleUpdateAsync(ITelegramBotClient botClient, Update update, CancellationToken ct)
    {
        try
        {
            if (update.Type == UpdateType.Message && update.Message?.Text is not null)
            {
                var chatId = update.Message.Chat.Id;
                var text = update.Message.Text.Trim();
                var state = _stateManager.GetOrCreate(chatId);

                if (state.Step != UserStep.None)
                {
                    if (text.Equals(BotCommands.Cancel, StringComparison.OrdinalIgnoreCase))
                    {
                        _stateManager.Reset(chatId);
                        await botClient.SendMessage(chatId, "Отменено.", cancellationToken: ct);
                        return;
                    }

                    if (text.StartsWith('/') && !text.Equals(BotCommands.Skip, StringComparison.OrdinalIgnoreCase))
                    {
                        _stateManager.Reset(chatId);
                        await CommandHandler.HandleCommandAsync(botClient, chatId, text, ct);
                        return;
                    }

                    await _fsmHandler.HandleFsmStepAsync(botClient, chatId, text, state, ct);
                }
                else
                {
                    if (text.StartsWith('/'))
                    {
                        await CommandHandler.HandleCommandAsync(botClient, chatId, text, ct); 
                    }
                    else
                    {
                        await botClient.SendMessage(
                            chatId,
                            $"Воспользуйтесь {BotCommands.Start}",
                            cancellationToken: ct);
                    }
                }
            }
            else if (update.Type == UpdateType.CallbackQuery && update.CallbackQuery is not null)
            {
                await _callbackHandler.HandleCallbackQueryAsync(botClient, update.CallbackQuery, ct);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");
            var chatId = update.Message?.Chat.Id ?? update.CallbackQuery?.Message?.Chat.Id;
            if (chatId.HasValue)
            {
                await botClient.SendMessage(chatId.Value, "⚠️ Техническая ошибка. Мы уже чиним!", cancellationToken: ct);
            }
        }
    }
}

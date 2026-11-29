using BirthdayNotifications.Data.Models.Constants;
using BirthdayNotifications.Interfaces;
using BirthdayNotifications.Managers;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace BirthdayNotifications.Services.Telegram;

public class CallbackHandler(
    IPersonRepository _personRepository,
    IReminderRuleRepository _ruleRepository,
    IReminderScheduler _reminderScheduler,
    UserStateManager _stateManager,
    MessageRenderer _renderer,
    FsmHandler _fsmHandler)
{
    public async Task HandleCallbackQueryAsync(ITelegramBotClient botClient, CallbackQuery query, CancellationToken ct)
    {
        var chatId = query.Message!.Chat.Id;
        var data = query.Data!;
        var state = _stateManager.GetOrCreate(chatId);

        await botClient.AnswerCallbackQuery(query.Id, cancellationToken: ct);

        if (data == CallbackActions.Ignore)
        {
            return;
        }

        // --- MAIN MENU ---
        if (data == CallbackActions.MenuStart)
        {
            await botClient.SendMessage(
                chatId,
                "👋 Главное меню:",
                replyMarkup: MenuBuilder.GetMainMenu(),
                cancellationToken: ct);
            return;
        }

        if (data == CallbackActions.MenuAdd)
        {
            state.Step = UserStep.AwaitingName;
            await botClient.SendMessage(
                chatId,
                "Введите имя человека:",
                replyMarkup: MenuBuilder.GetCancelKeyboard(),
                cancellationToken: ct);
            return;
        }

        if (data == CallbackActions.MenuCancel)
        {
            _stateManager.Reset(chatId);
            await botClient.SendMessage(
                chatId,
                "Отменено.",
                replyMarkup: MenuBuilder.GetMainMenu(),
                cancellationToken: ct);
            return;
        }

        if (data == CallbackActions.MenuSkip)
        {
            await _fsmHandler.HandleFsmStepAsync(botClient, chatId, BotCommands.Skip, state, ct);
            return;
        }

        // --- CONTACT LIST ---
        if (data == CallbackActions.MenuList || data.StartsWith(CallbackActions.PagePrefix))
        {
            var page = data == CallbackActions.MenuList ? 0 : int.Parse(data.Split('_').Last());
            await _renderer.ShowPagedListAsync(botClient, chatId, page, ct);
            return;
        }

        // --- TIME ZONE ---
        if (data == CallbackActions.MenuTimeZone)
        {
            await MessageRenderer.ShowTimeZoneRegionsMenuAsync(botClient, chatId, ct);
            return;
        }

        if (data.StartsWith(CallbackActions.TimeZoneRegionPrefix))
        {
            var region = data[CallbackActions.TimeZoneRegionPrefix.Length..];
            await MessageRenderer.ShowTimeZoneListAsync(botClient, chatId, region, 0, ct);
            return;
        }

        if (data.StartsWith(CallbackActions.TimeZonePagePrefix))
        {
            var parts = data[CallbackActions.TimeZonePagePrefix.Length..].Split('_');
            var region = parts[0];
            var page = int.Parse(parts[1]);
            await MessageRenderer.ShowTimeZoneListAsync(botClient, chatId, region, page, ct);
            return;
        }

        if (data == CallbackActions.TimeZoneCustomInput)
        {
            state.Step = UserStep.AwaitingCustomUtc;
            await botClient.SendMessage(
                chatId,
                "Введите смещение от UTC.\nПримеры:\n`+3` или `-5`\n`5.30` (для получасовых поясов)\n`UTC+05:00`",
                parseMode: ParseMode.Markdown,
                replyMarkup: MenuBuilder.GetCancelKeyboard(),
                cancellationToken: ct);
            return;
        }

        if (data.StartsWith(CallbackActions.TimeZonePrefix))
        {
            var tz = data[CallbackActions.TimeZonePrefix.Length..];
            await UpdateTimeZoneAsync(botClient, chatId, tz, ct);
            return;
        }

        // --- REMINDER TEMPLATES ---
        if (data == CallbackActions.MenuDefaultRules)
        {
            await _renderer.ShowDefaultRulesMenuAsync(botClient, chatId, 0, ct);
            return;
        }

        if (data.StartsWith(CallbackActions.DefaultRulePagePrefix))
        {
            var page = int.Parse(data.Split('_').Last());
            await _renderer.ShowDefaultRulesMenuAsync(botClient, chatId, page, ct);
            return;
        }

        if (data == CallbackActions.AddDefaultRule)
        {
            state.Step = UserStep.AwaitingDefaultRuleDays;
            await botClient.SendMessage(
                chatId,
                "За сколько дней до ДР напомнить? (0-30):",
                replyMarkup: MenuBuilder.GetCancelKeyboard(),
                cancellationToken: ct);
            return;
        }

        if (data.StartsWith(CallbackActions.DeleteDefaultRule + "_"))
        {
            var id = int.Parse(data.Split('_').Last());
            await _ruleRepository.DeleteDefaultRuleAsync(id, ct);
            await _renderer.ShowDefaultRulesMenuAsync(botClient, chatId, 0, ct);
            return;
        }

        // --- EDITING A CONTACT ---
        if (data.StartsWith(CallbackActions.EditName + "_"))
        {
            state.Step = UserStep.AwaitingEditName;
            state.TargetPersonId = int.Parse(data.Split('_').Last());
            await botClient.SendMessage(
                chatId,
                "Новое имя:",
                replyMarkup: MenuBuilder.GetCancelKeyboard(),
                cancellationToken: ct);
            return;
        }

        if (data.StartsWith(CallbackActions.EditDate + "_"))
        {
            state.Step = UserStep.AwaitingEditBirthDate;
            state.TargetPersonId = int.Parse(data.Split('_').Last());
            await botClient.SendMessage(
                chatId,
                "Новая дата (ДД.ММ.ГГГГ):",
                replyMarkup: MenuBuilder.GetCancelKeyboard(),
                cancellationToken: ct);
            return;
        }

        if (data.StartsWith(CallbackActions.EditDesc + "_"))
        {
            state.Step = UserStep.AwaitingEditDescription;
            state.TargetPersonId = int.Parse(data.Split('_').Last());
            await botClient.SendMessage(
                chatId,
                "Новое описание:",
                replyMarkup: MenuBuilder.GetCancelKeyboard(),
                cancellationToken: ct);
            return;
        }

        if (data.StartsWith(CallbackActions.Edit + "_"))
        {
            var id = int.Parse(data.Split('_').Last());
            var kb = new InlineKeyboardMarkup(
                [
                    [InlineKeyboardButton.WithCallbackData("Имя", $"{CallbackActions.EditName}_{id}")],
                    [InlineKeyboardButton.WithCallbackData("Дата рождения", $"{CallbackActions.EditDate}_{id}")],
                    [InlineKeyboardButton.WithCallbackData("Описание", $"{CallbackActions.EditDesc}_{id}")],
                    [InlineKeyboardButton.WithCallbackData("⬅️ Назад", CallbackActions.MenuList)]
                ]);
            await botClient.SendMessage(chatId, "Что изменить?", replyMarkup: kb, cancellationToken: ct);
            return;
        }

        // --- DELETING A CONTACT ---
        if (data.StartsWith(CallbackActions.Delete + "_"))
        {
            var personId = int.Parse(data.Split('_').Last());
            await _personRepository.DeleteAsync(personId, ct);
            await _reminderScheduler.UnSchedulePersonRemindersAsync(personId, ct);
            await _renderer.ShowPagedListAsync(botClient, chatId, 0, ct);
            return;
        }

        // --- CONTACT RULES ---
        if (data.StartsWith(CallbackActions.RulePagePrefix))
        {
            var parts = data[CallbackActions.RulePagePrefix.Length..].Split('_');
            var personId = int.Parse(parts[0]);
            var page = int.Parse(parts[1]);
            await _renderer.ShowRulesMenuAsync(botClient, chatId, personId, page, ct);
            return;
        }

        if (data.StartsWith(CallbackActions.Rule + "_"))
        {
            var personId = int.Parse(data.Split('_').Last());
            await _renderer.ShowRulesMenuAsync(botClient, chatId, personId, 0, ct);
            return;
        }

        if (data.StartsWith(CallbackActions.AddRule + "_"))
        {
            state.Step = UserStep.AwaitingRuleDays;
            state.TargetPersonId = int.Parse(data.Split('_').Last());
            await botClient.SendMessage(
                chatId,
                "За сколько дней до ДР напомнить? (0-30):",
                replyMarkup: MenuBuilder.GetCancelKeyboard(),
                cancellationToken: ct);
            return;
        }

        if (data.StartsWith(CallbackActions.DeleteRule + "_"))
        {
            var ruleId = int.Parse(data.Split('_').Last());
            var rule = await _ruleRepository.GetByIdAsync(ruleId, ct);
            if (rule is not null)
            {
                await _ruleRepository.DeleteAsync(ruleId, ct);
                await _reminderScheduler.UnScheduleRuleAsync(rule.PersonId, ruleId, ct);
                await _renderer.ShowRulesMenuAsync(botClient, chatId, rule.PersonId, 0, ct);
            }
            return;
        }

        if (data.StartsWith(CallbackActions.RuleToggle + "_"))
        {
            var ruleId = int.Parse(data.Split('_').Last());
            var rule = await _ruleRepository.GetByIdAsync(ruleId, ct);
            if (rule is not null)
            {
                rule.IsActive = !rule.IsActive;
                await _ruleRepository.UpdateAsync(rule, ct);

                var person = await _personRepository.GetByIdAndChatIdAsync(rule.PersonId, chatId, ct);
                if (person is not null)
                {
                    var tz = await _personRepository.GetChatTimeZoneAsync(chatId, ct);
                    await _reminderScheduler.ReschedulePersonRemindersAsync(person, tz, ct);
                }

                await _renderer.ShowRulesMenuAsync(botClient, chatId, rule.PersonId, 0, ct);
            }
            return;
        }
    }

    private async Task UpdateTimeZoneAsync(ITelegramBotClient botClient, long chatId, string tz, CancellationToken ct)
    {
        await _personRepository.SetChatTimeZoneAsync(chatId, tz, ct);
        var people = await _personRepository.GetByChatIdAsync(chatId, ct);
        foreach (var person in people)
        {
            await _reminderScheduler.ReschedulePersonRemindersAsync(person, tz, ct);
        }
        await botClient.SendMessage(
            chatId,
            $"✅ Часовой пояс обновлен на `{tz}`. Все напоминания пересчитаны!",
            parseMode: ParseMode.Markdown,
            replyMarkup: MenuBuilder.GetMainMenu(),
            cancellationToken: ct);
    }
}

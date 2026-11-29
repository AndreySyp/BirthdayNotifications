using BirthdayNotifications.Data.Models.Constants;
using BirthdayNotifications.Data.Models.Entities;
using BirthdayNotifications.Data.Models.Fsm;
using BirthdayNotifications.Helpers;
using BirthdayNotifications.Interfaces;
using BirthdayNotifications.Managers;
using FluentValidation;
using System.Globalization;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;

namespace BirthdayNotifications.Services.Telegram;

public class FsmHandler(
    IPersonRepository personRepository,
    IReminderRuleRepository ruleRepository,
    UserStateManager stateManager,
    IReminderScheduler reminderScheduler,
    IValidator<string> nameValidator,
    MessageRenderer renderer)
{
    private readonly IValidator<string> _nameValidator = nameValidator;
    private readonly IPersonRepository _personRepository = personRepository;
    private readonly IReminderScheduler _reminderScheduler = reminderScheduler;
    private readonly IReminderRuleRepository _ruleRepository = ruleRepository;
    private readonly MessageRenderer _renderer = renderer;
    private readonly UserStateManager _stateManager = stateManager;

    public async Task HandleFsmStepAsync(
        ITelegramBotClient botClient,
        long chatId,
        string text,
        UserState state,
        CancellationToken ct)
    {
        switch (state.Step)
        {
            case UserStep.AwaitingName:
            case UserStep.AwaitingEditName:
                var val = await _nameValidator.ValidateAsync(text, ct);
                if (!val.IsValid)
                {
                    await botClient.SendMessage(
                        chatId,
                        "❌ " + val.Errors.First().ErrorMessage,
                        replyMarkup: MenuBuilder.GetCancelKeyboard(),
                        cancellationToken: ct);
                    return;
                }

                if (state.Step == UserStep.AwaitingName)
                {
                    state.TempName = text;
                    state.Step = UserStep.AwaitingBirthDate;
                    await botClient.SendMessage(
                        chatId,
                        "Введите дату рождения (ДД.ММ.ГГГГ):",
                        replyMarkup: MenuBuilder.GetCancelKeyboard(),
                        cancellationToken: ct);
                }
                else
                {
                    var person = await _personRepository.GetByIdAndChatIdAsync(state.TargetPersonId!.Value, chatId, ct);
                    if (person is not null)
                    {
                        person.Name = text;
                        await _personRepository.UpdateAsync(person, ct);
                    }
                    _stateManager.Reset(chatId);
                    await botClient.SendMessage(
                        chatId,
                        "✅ Имя обновлено!",
                        replyMarkup: MenuBuilder.GetMainMenu(),
                        cancellationToken: ct);
                }
                break;

            case UserStep.AwaitingBirthDate:
            case UserStep.AwaitingEditBirthDate:
                var formats = new string[] { "dd.MM.yyyy", "d.M.yyyy", "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd" };
                if (DateOnly.TryParseExact(text, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var bd))
                {
                    if (state.Step == UserStep.AwaitingBirthDate)
                    {
                        state.TempBirthDate = bd;
                        state.Step = UserStep.AwaitingDescription;
                        await botClient.SendMessage(
                            chatId,
                            "Введите описание или пропустите:",
                            replyMarkup: MenuBuilder.GetSkipCancelKeyboard(),
                            cancellationToken: ct);
                    }
                    else
                    {
                        var person = await _personRepository.GetByIdAndChatIdAsync(state.TargetPersonId!.Value, chatId, ct);
                        if (person is not null)
                        {
                            person.BirthDate = bd;
                            await _personRepository.UpdateAsync(person, ct);
                        }
                        _stateManager.Reset(chatId);
                        await botClient.SendMessage(
                            chatId,
                            "✅ Дата обновлена!",
                            replyMarkup: MenuBuilder.GetMainMenu(),
                            cancellationToken: ct);
                    }
                }
                else
                {
                    await botClient.SendMessage(
                        chatId,
                        "❌ Неверный формат. Жду ДД.ММ.ГГГГ:",
                        replyMarkup: MenuBuilder.GetCancelKeyboard(),
                        cancellationToken: ct);
                }
                break;

            case UserStep.AwaitingDescription:
            case UserStep.AwaitingEditDescription:
                var desc = text.Equals(BotCommands.Skip, StringComparison.OrdinalIgnoreCase) ? null : text;

                if (state.Step == UserStep.AwaitingDescription)
                {
                    var person = new Person
                    {
                        ChatId = chatId,
                        Name = state.TempName!,
                        BirthDate = state.TempBirthDate!.Value,
                        Description = desc
                    };
                    await _personRepository.AddAsync(person, ct);

                    var defaultRules = await _ruleRepository.GetDefaultRulesAsync(chatId, ct);
                    if (defaultRules.Any())
                    {
                        foreach (var item in defaultRules)
                        {
                            person.ReminderRules
                                .Add(
                                    new ReminderRule
                                    {
                                        PersonId = person.Id,
                                        DaysBefore = item.DaysBefore,
                                        TimeOfDay = item.TimeOfDay,
                                        IsActive = true
                                    });
                        }
                        await _personRepository.UpdateAsync(person, ct);
                        var tz = await _personRepository.GetChatTimeZoneAsync(chatId, ct);
                        await _reminderScheduler.ReschedulePersonRemindersAsync(person, tz, ct);
                    }

                    _stateManager.Reset(chatId);
                    await botClient.SendMessage(
                        chatId,
                        $"✅ {person.Name} добавлен!",
                        replyMarkup: MenuBuilder.GetMainMenu(),
                        cancellationToken: ct);
                }
                else
                {
                    var person = await _personRepository.GetByIdAndChatIdAsync(state.TargetPersonId!.Value, chatId, ct);
                    if (person is not null)
                    {
                        person.Description = desc;
                        await _personRepository.UpdateAsync(person, ct);
                    }
                    _stateManager.Reset(chatId);
                    await botClient.SendMessage(
                        chatId,
                        "✅ Описание обновлено!",
                        replyMarkup: MenuBuilder.GetMainMenu(),
                        cancellationToken: ct);
                }
                break;

            case UserStep.AwaitingRuleDays:
                if (int.TryParse(text, out var days) && days >= 0 && days <= 30)
                {
                    state.TempName = days.ToString();
                    state.Step = UserStep.AwaitingRuleTime;
                    await botClient.SendMessage(
                        chatId,
                        "Введите время оповещения (ЧЧ:ММ или ЧЧ.ММ):",
                        replyMarkup: MenuBuilder.GetCancelKeyboard(),
                        cancellationToken: ct);
                }
                else
                {
                    await botClient.SendMessage(
                        chatId,
                        "❌ Введите целое число от 0 до 30:",
                        replyMarkup: MenuBuilder.GetCancelKeyboard(),
                        cancellationToken: ct);
                }
                break;

            case UserStep.AwaitingRuleTime:
                var timeText = text.Replace('.', ':');
                if (TimeOnly.TryParse(timeText, out var time))
                {
                    var person = await _personRepository.GetByIdAndChatIdAsync(state.TargetPersonId!.Value, chatId, ct);
                    if (person is not null)
                    {
                        var daysBefore = int.Parse(state.TempName!);

                        if (person.ReminderRules.Any(x => x.DaysBefore == daysBefore && x.TimeOfDay == time))
                        {
                            await botClient.SendMessage(
                                chatId,
                                "❌ Такое правило уже существует. Введите другое время:",
                                replyMarkup: MenuBuilder.GetCancelKeyboard(),
                                cancellationToken: ct);
                            return;
                        }

                        person.ReminderRules
                            .Add(
                                new ReminderRule
                                {
                                    PersonId = person.Id,
                                    DaysBefore = daysBefore,
                                    TimeOfDay = time,
                                    IsActive = true
                                });
                        await _personRepository.UpdateAsync(person, ct);

                        var tz = await _personRepository.GetChatTimeZoneAsync(chatId, ct);
                        await _reminderScheduler.ReschedulePersonRemindersAsync(person, tz, ct);
                    }
                    _stateManager.Reset(chatId);
                    await botClient.SendMessage(chatId, "✅ Правило добавлено!", cancellationToken: ct);
                    await _renderer.ShowRulesMenuAsync(botClient, chatId, state.TargetPersonId!.Value, 0, ct);
                }
                else
                {
                    await botClient.SendMessage(
                        chatId,
                        "❌ Неверный формат. Попробуйте ЧЧ:ММ или ЧЧ.ММ:",
                        replyMarkup: MenuBuilder.GetCancelKeyboard(),
                        cancellationToken: ct);
                }
                break;

            case UserStep.AwaitingDefaultRuleDays:
                if (int.TryParse(text, out var defDays) && defDays >= 0 && defDays <= 30)
                {
                    state.TempName = defDays.ToString();
                    state.Step = UserStep.AwaitingDefaultRuleTime;
                    await botClient.SendMessage(
                        chatId,
                        "Введите время (ЧЧ:ММ или ЧЧ.ММ):",
                        replyMarkup: MenuBuilder.GetCancelKeyboard(),
                        cancellationToken: ct);
                }
                else
                {
                    await botClient.SendMessage(
                        chatId,
                        "❌ Введите целое число от 0 до 30:",
                        replyMarkup: MenuBuilder.GetCancelKeyboard(),
                        cancellationToken: ct);
                }
                break;

            case UserStep.AwaitingDefaultRuleTime:
                var defTimeText = text.Replace('.', ':');
                if (TimeOnly.TryParse(defTimeText, out var defTime))
                {
                    await _ruleRepository.AddDefaultRuleAsync(
                        new DefaultReminderRule
                        {
                            ChatId = chatId,
                            DaysBefore = int.Parse(state.TempName!),
                            TimeOfDay = defTime
                        },
                        ct);

                    _stateManager.Reset(chatId);
                    await _renderer.ShowDefaultRulesMenuAsync(botClient, chatId, 0, ct);
                }
                else
                {
                    await botClient.SendMessage(
                        chatId,
                        "❌ Неверный формат. Жду ЧЧ:ММ:",
                        replyMarkup: MenuBuilder.GetCancelKeyboard(),
                        cancellationToken: ct);
                }
                break;

            case UserStep.AwaitingCustomUtc:
            {
                if (!text.Any(char.IsDigit))
                {
                    await botClient.SendMessage(
                        chatId,
                        "❌ Ввод должен содержать цифры. Попробуйте, например: `+3` или `-5`:",
                        parseMode: ParseMode.Markdown,
                        replyMarkup: MenuBuilder.GetCancelKeyboard(),
                        cancellationToken: ct);
                    return;
                }

                var customTz = TimeZoneHelper.GetTimeZoneInfo(text);
                var cleanInput = text.ToUpperInvariant()
                    .Replace("UTC", string.Empty)
                    .Replace("+", string.Empty)
                    .Replace("-", string.Empty)
                    .Replace(":", ".")
                    .Replace(",", ".")
                    .Trim();
                if (customTz == TimeZoneInfo.Utc && cleanInput != "0" && cleanInput != "00" && cleanInput != "00.00")
                {
                    await botClient.SendMessage(
                        chatId,
                        "❌ Не удалось распознать часовой пояс. Попробуйте формат `+3` или `5.30`:",
                        parseMode: ParseMode.Markdown,
                        replyMarkup: MenuBuilder.GetCancelKeyboard(),
                        cancellationToken: ct);
                    return;
                }

                var savedTzString = text.ToUpperInvariant().Trim();
                if (!savedTzString.StartsWith("UTC") && !savedTzString.StartsWith("+") && !savedTzString.StartsWith("-"))
                {
                    savedTzString = "+" + savedTzString;
                }

                if (!savedTzString.StartsWith("UTC"))
                {
                    savedTzString = "UTC" + savedTzString;
                }

                await _personRepository.SetChatTimeZoneAsync(chatId, savedTzString, ct);

                var people = await _personRepository.GetByChatIdAsync(chatId, ct);
                foreach (var item in people)
                {
                    await _reminderScheduler.ReschedulePersonRemindersAsync(item, savedTzString, ct);
                }

                _stateManager.Reset(chatId);
                await botClient.SendMessage(chatId, $"✅ Часовой пояс сохранён как **{savedTzString}**. Все напоминания пересчитаны!", parseMode: ParseMode.Markdown, replyMarkup: MenuBuilder.GetMainMenu(), cancellationToken: ct);
            }
                break;
        }
    }
}

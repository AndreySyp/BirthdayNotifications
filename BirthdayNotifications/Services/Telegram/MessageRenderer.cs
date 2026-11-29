using BirthdayNotifications.Data.Models.Constants;
using BirthdayNotifications.Helpers;
using BirthdayNotifications.Interfaces;
using Telegram.Bot;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace BirthdayNotifications.Services.Telegram;

public class MessageRenderer(IPersonRepository personRepository, IReminderRuleRepository ruleRepository)
{
    private readonly IPersonRepository _personRepository = personRepository;
    private readonly IReminderRuleRepository _ruleRepository = ruleRepository;

    public async Task ShowDefaultRulesMenuAsync(
        ITelegramBotClient botClient,
        long chatId,
        int page,
        CancellationToken ct)
    {
        var allRules = (await _ruleRepository.GetDefaultRulesAsync(chatId, ct)).ToList();

        var pageSize = 3;
        var totalPages = (int)Math.Ceiling((double)allRules.Count / pageSize);
        if (totalPages == 0)
        {
            totalPages = 1;
        }

        var rulesToShow = allRules.Skip(page * pageSize).Take(pageSize).ToList();
        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"⚙️ <b>Шаблоны напоминаний</b> (Стр. {page + 1} из {totalPages}):\n");
        sb.AppendLine("<i>Эти правила будут автоматически добавляться всем новым контактам.</i>\n");

        var rows = new List<InlineKeyboardButton[]>();
        foreach (var rule in rulesToShow)
        {
            var when = rule.DaysBefore == 0 ? "В день рождения" : $"За {rule.DaysBefore} дн.";
            rows.Add([InlineKeyboardButton.WithCallbackData($"{when} в {rule.TimeOfDay:HH:mm}", CallbackActions.Ignore)]);
            rows.Add([InlineKeyboardButton.WithCallbackData("❌ Удалить", $"{CallbackActions.DeleteDefaultRule}_{rule.Id}")]);
        }

        if (totalPages > 1)
        {
            var navRow = new List<InlineKeyboardButton>();
            if (page > 0)
            {
                navRow.Add(
                    InlineKeyboardButton.WithCallbackData("⬅️", $"{CallbackActions.DefaultRulePagePrefix}{page - 1}"));
            }

            navRow.Add(InlineKeyboardButton.WithCallbackData($"{page + 1} / {totalPages}", CallbackActions.Ignore));
            if (page < totalPages - 1)
            {
                navRow.Add(
                    InlineKeyboardButton.WithCallbackData("➡️", $"{CallbackActions.DefaultRulePagePrefix}{page + 1}"));
            }

            rows.Add(navRow.ToArray());
        }

        rows.Add([InlineKeyboardButton.WithCallbackData("➕ Добавить шаблон", CallbackActions.AddDefaultRule)]);
        rows.Add([InlineKeyboardButton.WithCallbackData("🔙 В главное меню", CallbackActions.MenuStart)]);

        await botClient.SendMessage(
            chatId,
            sb.ToString(),
            parseMode: ParseMode.Html,
            replyMarkup: new InlineKeyboardMarkup(rows),
            cancellationToken: ct);
    }

    public async Task ShowPagedListAsync(ITelegramBotClient botClient, long chatId, int page, CancellationToken ct)
    {
        var pageSize = 5;
        var result = await _personRepository.GetPagedByChatIdAsync(chatId, page, pageSize, ct);

        if (!result.Items.Any())
        {
            await botClient.SendMessage(
                chatId,
                "Список пуст. Добавьте кого-нибудь через меню.",
                replyMarkup: MenuBuilder.GetMainMenu(),
                cancellationToken: ct);
            return;
        }

        var headerText = $"📋 <b>Ваши контакты</b> (Стр. {page + 1} из {result.TotalPages}):";
        var keyboardRows = new List<InlineKeyboardButton[]>();

        foreach (var item in result.Items)
        {
            var shortDesc = string.IsNullOrEmpty(item.Description) ? string.Empty : $" | {item.Description}";
            var btnText = $"👤 {item.Name} | {item.BirthDate:dd.MM.yyyy}{shortDesc}";

            keyboardRows.Add([InlineKeyboardButton.WithCallbackData(btnText, $"{CallbackActions.Edit}_{item.Id}")]);
            keyboardRows.Add(
                [
                    InlineKeyboardButton.WithCallbackData("🔔 Оповещения", $"{CallbackActions.Rule}_{item.Id}"),
                    InlineKeyboardButton.WithCallbackData("❌ Удалить", $"{CallbackActions.Delete}_{item.Id}")
                ]);
        }

        var navRow = new List<InlineKeyboardButton>();
        if (page > 0)
        {
            navRow.Add(InlineKeyboardButton.WithCallbackData("⬅️", $"{CallbackActions.PagePrefix}{page - 1}"));
        }

        navRow.Add(InlineKeyboardButton.WithCallbackData($"{page + 1} / {result.TotalPages}", CallbackActions.Ignore));

        if (page < result.TotalPages - 1)
        {
            navRow.Add(InlineKeyboardButton.WithCallbackData("➡️", $"{CallbackActions.PagePrefix}{page + 1}"));
        }

        keyboardRows.Add(navRow.ToArray());

        keyboardRows.Add([InlineKeyboardButton.WithCallbackData("🔙 В главное меню", CallbackActions.MenuStart)]);

        await botClient.SendMessage(
            chatId: chatId,
            text: headerText,
            parseMode: ParseMode.Html,
            replyMarkup: new InlineKeyboardMarkup(keyboardRows),
            cancellationToken: ct);
    }

    public async Task ShowRulesMenuAsync(
        ITelegramBotClient botClient,
        long chatId,
        int personId,
        int page,
        CancellationToken ct)
    {
        var person = await _personRepository.GetByIdAndChatIdAsync(personId, chatId, ct);
        if (person is null)
        {
            return;
        }

        var allRules = person.ReminderRules.ToList();
        var pageSize = 3;
        var totalPages = (int)Math.Ceiling((double)allRules.Count / pageSize);
        if (totalPages == 0)
        {
            totalPages = 1;
        }

        var rulesToShow = allRules.Skip(page * pageSize).Take(pageSize).ToList();

        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"🔔 <b>Оповещения для {person.Name}</b> (Стр. {page + 1} из {totalPages}):\n");

        var rows = new List<InlineKeyboardButton[]>();
        if (allRules.Count == 0)
        {
            sb.AppendLine("<i>У этого контакта пока нет правил.</i>");
        }
        else
        {
            foreach (var rule in rulesToShow)
            {
                var statusIcon = rule.IsActive ? "🟢" : "🔴";
                var when = rule.DaysBefore == 0 ? "В день рождения" : $"За {rule.DaysBefore} дн.";
                var ruleInfo = $"{statusIcon} {when} в {rule.TimeOfDay:HH:mm}";

                rows.Add([InlineKeyboardButton.WithCallbackData(ruleInfo, CallbackActions.Ignore)]);

                var toggleText = rule.IsActive ? "⏸ Выключить" : "▶️ Включить";
                rows.Add(
                    [
                        InlineKeyboardButton.WithCallbackData(toggleText, $"{CallbackActions.RuleToggle}_{rule.Id}"),
                        InlineKeyboardButton.WithCallbackData("❌ Удалить", $"{CallbackActions.DeleteRule}_{rule.Id}")
                    ]);
            }
        }

        if (totalPages > 1)
        {
            var navRow = new List<InlineKeyboardButton>();
            if (page > 0)
            {
                navRow.Add(
                    InlineKeyboardButton.WithCallbackData(
                        "⬅️",
                        $"{CallbackActions.RulePagePrefix}{personId}_{page - 1}"));
            }

            navRow.Add(InlineKeyboardButton.WithCallbackData($"{page + 1} / {totalPages}", CallbackActions.Ignore));
            if (page < totalPages - 1)
            {
                navRow.Add(
                    InlineKeyboardButton.WithCallbackData(
                        "➡️",
                        $"{CallbackActions.RulePagePrefix}{personId}_{page + 1}"));
            }

            rows.Add(navRow.ToArray());
        }

        rows.Add([InlineKeyboardButton.WithCallbackData("➕ Добавить новое правило", $"{CallbackActions.AddRule}_{personId}")]);
        rows.Add([InlineKeyboardButton.WithCallbackData("🔙 Назад к контактам", CallbackActions.MenuList)]);

        await botClient.SendMessage(
            chatId,
            sb.ToString(),
            parseMode: ParseMode.Html,
            replyMarkup: new InlineKeyboardMarkup(rows),
            cancellationToken: ct);
    }

    public static async Task ShowTimeZoneRegionsMenuAsync(
        ITelegramBotClient botClient,
        long chatId,
        CancellationToken ct)
    {
        var regions = TimeZoneProvider.GetRegions().ToList();
        var rows = new List<InlineKeyboardButton[]>();

        for (var i = 0; i < regions.Count; i += 2)
        {
            var row = new List<InlineKeyboardButton>
            {
                InlineKeyboardButton.WithCallbackData(regions[i], $"{CallbackActions.TimeZoneRegionPrefix}{regions[i]}")
            };
            if (i + 1 < regions.Count)
            {
                row.Add(
                    InlineKeyboardButton.WithCallbackData(
                        regions[i + 1],
                        $"{CallbackActions.TimeZoneRegionPrefix}{regions[i + 1]}"));
            }

            rows.Add(row.ToArray());
        }

        rows.Add(
            [InlineKeyboardButton.WithCallbackData("✏️ Ввести UTC вручную", CallbackActions.TimeZoneCustomInput)]);
        rows.Add([InlineKeyboardButton.WithCallbackData("🔙 В главное меню", CallbackActions.MenuStart)]);

        await botClient.SendMessage(
            chatId,
            "🌍 Выберите регион, в котором находится ваш город:",
            replyMarkup: new InlineKeyboardMarkup(rows),
            cancellationToken: ct);
    }

    public static async Task ShowTimeZoneListAsync(
        ITelegramBotClient botClient,
        long chatId,
        string region,
        int page,
        CancellationToken ct)
    {
        var allZones = TimeZoneProvider.GetZones(region);
        var groupedZones = allZones
            .GroupBy(x => x.IanaId)
            .Select(
                x =>
                {
                    var flag = x.First().Flag;
                    var cities = string.Join(", ", x.Select(z => z.City));
                    var offsetStr = string.Empty;

                    var tz = TimeZoneHelper.GetTimeZoneInfo(x.Key);
                    var offset = tz.GetUtcOffset(DateTime.UtcNow);
                    var sign = offset.TotalMinutes < 0 ? "-" : "+";
                    var absOffset = offset.Duration();
                    offsetStr = $" (UTC{sign}{absOffset.Hours:D2}:{absOffset.Minutes:D2})";

                    return new { IanaId = x.Key, ButtonText = $"{flag} {cities}{offsetStr}" };
                })
            .ToList();

        var pageSize = 8;
        var totalPages = (int)Math.Ceiling((double)groupedZones.Count / pageSize);
        if (totalPages == 0)
        {
            totalPages = 1;
        }

        var zonesToShow = groupedZones.Skip(page * pageSize).Take(pageSize).ToList();
        var rows = new List<InlineKeyboardButton[]>();

        foreach (var zone in zonesToShow)
        {
            rows.Add([InlineKeyboardButton.WithCallbackData(zone.ButtonText, $"{CallbackActions.TimeZonePrefix}{zone.IanaId}")]);
        }

        if (totalPages > 1)
        {
            var navRow = new List<InlineKeyboardButton>();
            if (page > 0)
            {
                navRow.Add(InlineKeyboardButton.WithCallbackData("⬅️", $"{CallbackActions.TimeZonePagePrefix}{region}_{page - 1}"));
            }

            navRow.Add(InlineKeyboardButton.WithCallbackData($"{page + 1} / {totalPages}", CallbackActions.Ignore));
            if (page < totalPages - 1)
            {
                navRow.Add(InlineKeyboardButton.WithCallbackData("➡️", $"{CallbackActions.TimeZonePagePrefix}{region}_{page + 1}"));
            }

            rows.Add(navRow.ToArray());
        }

        rows.Add([InlineKeyboardButton.WithCallbackData("✏️ Ввести UTC вручную", CallbackActions.TimeZoneCustomInput)]);
        rows.Add([InlineKeyboardButton.WithCallbackData("🔙 Назад к регионам", CallbackActions.MenuTimeZone)]);

        await botClient.SendMessage(
            chatId,
            $"🌍 Выберите ваш город (регион: {region}):",
            replyMarkup: new InlineKeyboardMarkup(rows),
            cancellationToken: ct);
    }
}

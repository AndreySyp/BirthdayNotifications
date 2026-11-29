using BirthdayNotifications.Data.Models.Constants;
using Telegram.Bot.Types.ReplyMarkups;

namespace BirthdayNotifications.Services.Telegram;

public static class MenuBuilder
{
    public static InlineKeyboardMarkup GetCancelKeyboard()
    {
        return new(
            [
                [InlineKeyboardButton.WithCallbackData("❌ Отмена", CallbackActions.MenuCancel)]
            ]);
    }

    public static InlineKeyboardMarkup GetMainMenu()
    {
        return new(
            [
                [ InlineKeyboardButton.WithCallbackData("➕ Добавить человека", CallbackActions.MenuAdd) ],
                [ InlineKeyboardButton.WithCallbackData("📋 Мои контакты", CallbackActions.MenuList) ],
                [ InlineKeyboardButton.WithCallbackData("⚙️ Шаблоны напоминаний", CallbackActions.MenuDefaultRules)],
                [ InlineKeyboardButton.WithCallbackData("⚙️ Часовой пояс", CallbackActions.MenuTimeZone) ]
            ]);
    }

    public static InlineKeyboardMarkup GetSkipCancelKeyboard()
    {
        return new(
            [
                [ InlineKeyboardButton.WithCallbackData("⏭ Пропустить", CallbackActions.MenuSkip) ],
                [ InlineKeyboardButton.WithCallbackData("❌ Отмена", CallbackActions.MenuCancel) ]
            ]);
    }
}

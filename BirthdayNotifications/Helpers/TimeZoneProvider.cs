using BirthdayNotifications.Data.Models.DTO;

namespace BirthdayNotifications.Helpers;

public static class TimeZoneProvider
{
    public static readonly Dictionary<string, List<TimeZoneOption>> ZonesByRegion = new()
    {
        ["Europe"] =
        [
            new() { Flag = "🇷🇺", City = "Москва", IanaId = "Europe/Moscow" },
            new() { Flag = "🇷🇺", City = "Санкт-Петербург", IanaId = "Europe/Moscow" },
            new() { Flag = "🇷🇺", City = "Калининград", IanaId = "Europe/Kaliningrad" },
            new() { Flag = "🇷🇺", City = "Самара", IanaId = "Europe/Samara" },
            new() { Flag = "🇬🇧", City = "Лондон", IanaId = "Europe/London" },
            new() { Flag = "🇩🇪", City = "Берлин", IanaId = "Europe/Berlin" },
            new() { Flag = "🇫🇷", City = "Париж", IanaId = "Europe/Paris" },
            new() { Flag = "🇪🇸", City = "Мадрид", IanaId = "Europe/Madrid" },
            new() { Flag = "🇮🇹", City = "Рим", IanaId = "Europe/Rome" },
            new() { Flag = "🇳🇱", City = "Амстердам", IanaId = "Europe/Amsterdam" },
            new() { Flag = "🇨🇭", City = "Цюрих", IanaId = "Europe/Zurich" },
            new() { Flag = "🇸🇪", City = "Стокгольм", IanaId = "Europe/Stockholm" },
            new() { Flag = "🇳🇴", City = "Осло", IanaId = "Europe/Oslo" },
            new() { Flag = "🇩🇰", City = "Копенгаген", IanaId = "Europe/Copenhagen" },
            new() { Flag = "🇫🇮", City = "Хельсинки", IanaId = "Europe/Helsinki" },
            new() { Flag = "🇵🇱", City = "Варшава", IanaId = "Europe/Warsaw" },
            new() { Flag = "🇺🇦", City = "Киев", IanaId = "Europe/Kiev" },
            new() { Flag = "🇹🇷", City = "Стамбул", IanaId = "Europe/Istanbul" },
            new() { Flag = "🇬🇷", City = "Афины", IanaId = "Europe/Athens" },
            new() { Flag = "🇵🇹", City = "Лиссабон", IanaId = "Europe/Lisbon" }
        ],
        ["Asia"] =
        [
            new() { Flag = "🇷🇺", City = "Екатеринбург", IanaId = "Asia/Yekaterinburg" },
            new() { Flag = "🇷🇺", City = "Новосибирск", IanaId = "Asia/Novosibirsk" },
            new() { Flag = "🇷🇺", City = "Красноярск", IanaId = "Asia/Krasnoyarsk" },
            new() { Flag = "🇷🇺", City = "Иркутск", IanaId = "Asia/Irkutsk" },
            new() { Flag = "🇷🇺", City = "Владивосток", IanaId = "Asia/Vladivostok" },
            new() { Flag = "🇰🇿", City = "Алматы", IanaId = "Asia/Almaty" },
            new() { Flag = "🇺🇿", City = "Ташкент", IanaId = "Asia/Tashkent" },
            new() { Flag = "🇬🇪", City = "Тбилиси", IanaId = "Asia/Tbilisi" },
            new() { Flag = "🇦🇲", City = "Ереван", IanaId = "Asia/Yerevan" },
            new() { Flag = "🇦🇿", City = "Баку", IanaId = "Asia/Baku" },
            new() { Flag = "🇦🇪", City = "Дубай", IanaId = "Asia/Dubai" },
            new() { Flag = "🇸🇦", City = "Эр-Рияд", IanaId = "Asia/Riyadh" },
            new() { Flag = "🇮🇱", City = "Иерусалим", IanaId = "Asia/Jerusalem" },
            new() { Flag = "🇮🇳", City = "Калькутта", IanaId = "Asia/Kolkata" },
            new() { Flag = "🇨🇳", City = "Шанхай", IanaId = "Asia/Shanghai" },
            new() { Flag = "🇭🇰", City = "Гонконг", IanaId = "Asia/Hong_Kong" },
            new() { Flag = "🇸🇬", City = "Сингапур", IanaId = "Asia/Singapore" },
            new() { Flag = "🇯🇵", City = "Токио", IanaId = "Asia/Tokyo" },
            new() { Flag = "🇰🇷", City = "Сеул", IanaId = "Asia/Seoul" },
            new() { Flag = "🇹🇭", City = "Бангкок", IanaId = "Asia/Bangkok" },
            new() { Flag = "🇻🇳", City = "Ханой", IanaId = "Asia/Ho_Chi_Minh" },
            new() { Flag = "🇮🇩", City = "Джакарта", IanaId = "Asia/Jakarta" }
        ],
        ["America"] =
        [
            new() { Flag = "🇺🇸", City = "Нью-Йорк", IanaId = "America/New_York" },
            new() { Flag = "🇺🇸", City = "Чикаго", IanaId = "America/Chicago" },
            new() { Flag = "🇺🇸", City = "Денвер", IanaId = "America/Denver" },
            new() { Flag = "🇺🇸", City = "Лос-Анджелес", IanaId = "America/Los_Angeles" },
            new() { Flag = "🇺🇸", City = "Анкоридж", IanaId = "America/Anchorage" },
            new() { Flag = "🇺🇸", City = "Гонолулу", IanaId = "Pacific/Honolulu" },
            new() { Flag = "🇨🇦", City = "Торонто", IanaId = "America/Toronto" },
            new() { Flag = "🇨🇦", City = "Ванкувер", IanaId = "America/Vancouver" },
            new() { Flag = "🇲🇽", City = "Мехико", IanaId = "America/Mexico_City" },
            new() { Flag = "🇧🇷", City = "Сан-Паулу", IanaId = "America/Sao_Paulo" },
            new() { Flag = "🇦🇷", City = "Буэнос-Айрес", IanaId = "America/Argentina/Buenos_Aires" },
            new() { Flag = "🇨🇱", City = "Сантьяго", IanaId = "America/Santiago" },
            new() { Flag = "🇨🇴", City = "Богота", IanaId = "America/Bogota" },
            new() { Flag = "🇵🇪", City = "Лима", IanaId = "America/Lima" }
        ],
        ["Africa"] =
        [
            new() { Flag = "🇪🇬", City = "Каир", IanaId = "Africa/Cairo" },
            new() { Flag = "🇿🇦", City = "Йоханнесбург", IanaId = "Africa/Johannesburg" },
            new() { Flag = "🇳🇬", City = "Лагос", IanaId = "Africa/Lagos" },
            new() { Flag = "🇰🇪", City = "Найроби", IanaId = "Africa/Nairobi" },
            new() { Flag = "🇲🇦", City = "Касабланка", IanaId = "Africa/Casablanca" },
            new() { Flag = "🇪🇹", City = "Аддис-Абеба", IanaId = "Africa/Addis_Ababa" },
            new() { Flag = "🇬🇭", City = "Аккра", IanaId = "Africa/Accra" }
        ],
        ["Australia & Oceania"] =
        [
            new() { Flag = "🇦🇺", City = "Сидней", IanaId = "Australia/Sydney" },
            new() { Flag = "🇦🇺", City = "Мельбурн", IanaId = "Australia/Melbourne" },
            new() { Flag = "🇦🇺", City = "Брисбен", IanaId = "Australia/Brisbane" },
            new() { Flag = "🇦🇺", City = "Перт", IanaId = "Australia/Perth" },
            new() { Flag = "🇦🇺", City = "Аделаида", IanaId = "Australia/Adelaide" },
            new() { Flag = "🇳🇿", City = "Окленд", IanaId = "Pacific/Auckland" },
            new() { Flag = "🇫🇯", City = "Фиджи", IanaId = "Pacific/Fiji" }
        ],
        ["UTC"] =
        [
            new() { Flag = "🌍", City = "Всемирное координированное время", IanaId = "UTC" }
        ]
    };

    public static IEnumerable<string> GetRegions() => ZonesByRegion.Keys;

    public static List<TimeZoneOption> GetZones(string region) => ZonesByRegion[region];
}

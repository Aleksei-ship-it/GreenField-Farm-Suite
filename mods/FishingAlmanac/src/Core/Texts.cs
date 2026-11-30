using System;
using System.Collections.Generic;

namespace FishingAlmanac.Core;

/// <summary>
/// Small inline EN/RU phrase book. Kept independent from Terraria types so it can be unit tested.
/// </summary>
public static class Texts
{
    private static readonly Dictionary<string, string[]> Lines = new(StringComparer.Ordinal)
    {
        ["title"] = new[] { "Fishing Almanac", "Альманах рыбалки" },
        ["subtitle"] = new[] { "Quiet days on the water", "Тихие дни у воды" },
        ["tab.today"] = new[] { "Today", "Сегодня" },
        ["tab.forecast"] = new[] { "Bite window", "Окно клёва" },
        ["tab.log"] = new[] { "Catch log", "Журнал уловов" },
        ["btn.close"] = new[] { "Close [Esc]", "Закрыть [Esc]" },
        ["btn.postcard"] = new[] { "Postcard [P]", "Открытка [P]" },
        ["btn.back"] = new[] { "Back to book", "Назад к книге" },
        ["btn.older"] = new[] { "< Older", "< Старее" },
        ["btn.newer"] = new[] { "Newer >", "Новее >" },
        ["key.book"] = new[] { "J - book of conditions", "J - книга условий" },
        ["key.window"] = new[] { "G - bite window", "G - окно клёва" },
        ["key.postcard"] = new[] { "P - postcard", "P - открытка" },
        ["label.conditions"] = new[] { "Conditions", "Условия" },
        ["label.weather"] = new[] { "Weather", "Погода" },
        ["label.sky"] = new[] { "Time of day", "Время суток" },
        ["label.moon"] = new[] { "Moon", "Луна" },
        ["label.biome"] = new[] { "Place", "Место" },
        ["label.score"] = new[] { "Almanac score", "Оценка альманаха" },
        ["label.bait"] = new[] { "Bait", "Наживка" },
        ["label.power"] = new[] { "Fishing power", "Сила рыбалки" },
        ["label.caught"] = new[] { "Catch", "Улов" },
        ["label.unknown"] = new[] { "unknown catch", "неизвестный улов" },
        ["label.none"] = new[] { "no bait", "без наживки" },
        ["label.empty"] = new[] { "No catches recorded yet.", "Уловов пока не записано." },
        ["note.score"] = new[] { "A cozy indicator of the moment, not a gameplay bonus.", "Уютный показатель момента, не игровой бонус." },
        ["forecast.header"] = new[] { "The next hours", "Ближайшие часы" },
        ["forecast.best"] = new[] { "A bright window", "Светлое окно" },
        ["forecast.good"] = new[] { "A good window", "Хорошее окно" },
        ["forecast.quiet"] = new[] { "A quiet window", "Тихое окно" },
        ["forecast.slow"] = new[] { "Take your time", "Неспешный час" },
        ["forecast.note"] = new[] { "This is a journal forecast. It never changes the game's catch rates.", "Это прогноз дневника. Он никогда не меняет шансы поимки в игре." },
        ["log.header"] = new[] { "Recent catches", "Последние уловы" },
        ["log.count"] = new[] { "recorded", "записано" },
        ["command.empty"] = new[] { "The catch log is empty.", "Журнал уловов пуст." },
        ["command.header"] = new[] { "Fishing Almanac - recent catches", "Альманах рыбалки - последние уловы" },
        ["postcard.title"] = new[] { "A day on the water", "День у воды" },
        ["weather.0"] = new[] { "Clear", "Ясно" },
        ["weather.1"] = new[] { "Rain", "Дождь" },
        ["weather.2"] = new[] { "Storm", "Гроза" },
        ["part.0"] = new[] { "Day", "День" },
        ["part.1"] = new[] { "Night", "Ночь" },
        ["moon.0"] = new[] { "Full moon", "Полнолуние" },
        ["moon.1"] = new[] { "Waning gibbous", "Убывающая луна" },
        ["moon.2"] = new[] { "Third quarter", "Последняя четверть" },
        ["moon.3"] = new[] { "Waning crescent", "Убывающий серп" },
        ["moon.4"] = new[] { "New moon", "Новолуние" },
        ["moon.5"] = new[] { "Waxing crescent", "Растущий серп" },
        ["moon.6"] = new[] { "First quarter", "Первая четверть" },
        ["moon.7"] = new[] { "Waxing gibbous", "Растущая луна" },
        ["biome.0"] = new[] { "Ocean", "Океан" },
        ["biome.1"] = new[] { "Snow", "Снега" },
        ["biome.2"] = new[] { "Desert", "Пустыня" },
        ["biome.3"] = new[] { "Jungle", "Джунгли" },
        ["biome.4"] = new[] { "Underground", "Подземелье" },
        ["biome.5"] = new[] { "Sky", "Небеса" },
        ["biome.6"] = new[] { "Forest", "Лес" },
        ["biome.7"] = new[] { "Elsewhere", "Другое место" },
    };

    public static IReadOnlyCollection<string> Keys => Lines.Keys;

    public static bool IsRussian(string cultureName)
    {
        return !string.IsNullOrEmpty(cultureName) && cultureName.StartsWith("ru", StringComparison.OrdinalIgnoreCase);
    }

    public static string Get(string key, bool russian)
    {
        if (!Lines.TryGetValue(key, out string[] pair))
            return key;

        return pair[russian ? 1 : 0];
    }
}


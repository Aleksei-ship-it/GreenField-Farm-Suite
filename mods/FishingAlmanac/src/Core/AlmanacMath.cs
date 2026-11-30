using System;

namespace FishingAlmanac.Core;

/// <summary>
/// Pure calculations for the almanac. This class never touches Terraria state and is unit tested.
/// The score is a journal/atmosphere indicator only - it does not influence fishing in any way.
/// </summary>
public static class AlmanacMath
{
    public const int MinutePerDay = 1440;
    public const int DayMinutes = 900; // Terraria day = 54000 ticks = 900 in-game minutes
    public const int NightMinutes = 540; // Terraria night = 32400 ticks = 540 in-game minutes

    public static int Clamp(int value, int min, int max)
    {
        return value < min ? min : value > max ? max : value;
    }

    public static int MoonBonus(int phase)
    {
        int p = ((phase % 8) + 8) % 8;
        return p switch
        {
            0 => 6,
            1 => 3,
            2 => 1,
            3 => -2,
            4 => -4,
            5 => -2,
            6 => 1,
            7 => 3,
            _ => 0,
        };
    }

    public static int WeatherBonus(int weather)
    {
        return weather switch
        {
            1 => 12, // rain
            2 => 6,  // storm
            _ => 0,  // clear
        };
    }

    public static int PartBonus(int part)
    {
        return part == 1 ? 6 : 0;
    }

    public static int Score(int weather, int part, int moon)
    {
        int raw = 40 + WeatherBonus(weather) + PartBonus(part) + MoonBonus(moon);
        return Clamp(raw, 0, 100);
    }

    public static int Mood(int score)
    {
        if (score >= 55) return 0;
        if (score >= 45) return 1;
        if (score >= 35) return 2;
        return 3;
    }

    public static string MoodKey(int mood)
    {
        return "forecast." + (mood switch
        {
            0 => "best",
            1 => "good",
            2 => "quiet",
            _ => "slow",
        });
    }

    /// <summary>Converts Terraria's Main.time/dayTime pair into a 0..1439 minute of the in-game day.</summary>
    public static int ToMinute(double gameTime, bool dayTime)
    {
        if (gameTime < 0) gameTime = 0;
        int minute = (int)(gameTime / 60d);
        return Clamp(dayTime ? minute : DayMinutes + minute, 0, MinutePerDay - 1);
    }

    public static string MinuteToClock(int minute)
    {
        int m = Clamp(minute, 0, MinutePerDay - 1);
        int hours = m / 60;
        int minutes = m % 60;
        return hours.ToString("00") + ":" + minutes.ToString("00");
    }

    /// <summary>Score of a future slot. Weather and moon are carried over from the current moment.</summary>
    public static int ForecastScore(int currentMinute, int weather, int moon, int slot, int stepMinutes = 30)
    {
        int minute = Clamp(currentMinute + slot * stepMinutes, 0, MinutePerDay - 1);
        int part = minute < DayMinutes ? 0 : 1;
        return Score(weather, part, moon);
    }

    public static int SafeInt(string value, int fallback = 0)
    {
        return int.TryParse(value, out int parsed) ? parsed : fallback;
    }
}


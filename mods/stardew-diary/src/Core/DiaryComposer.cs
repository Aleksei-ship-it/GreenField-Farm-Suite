using System;
using System.Collections.Generic;
using GreenField.Diary.Models;

namespace GreenField.Diary.Core
{
    /// <summary>How the day felt, used for the mood badge and the morning line.</summary>
    public enum DiaryMood
    {
        Great,
        Good,
        Quiet,
        Hard
    }

    /// <summary>A localizable sentence with its formatting arguments.</summary>
    public sealed class DiarySentence
    {
        public DiarySentence(string key, params object[] args)
        {
            this.Key = key;
            this.Args = args;
        }

        public string Key { get; }

        public object[] Args { get; }
    }

    /// <summary>
    /// Pure story rules: no game state, no translations, no I/O. Everything here is
    /// deterministic so the prose can be unit-tested without starting Stardew Valley.
    /// </summary>
    public static class DiaryComposer
    {
        public static string Normalize(string? weather)
        {
            string raw = weather ?? string.Empty;
            if (raw.IndexOf("rain", StringComparison.OrdinalIgnoreCase) >= 0)
                return "rain";
            if (raw.IndexOf("storm", StringComparison.OrdinalIgnoreCase) >= 0)
                return "storm";
            if (raw.IndexOf("snow", StringComparison.OrdinalIgnoreCase) >= 0)
                return "snow";
            if (raw.IndexOf("sun", StringComparison.OrdinalIgnoreCase) >= 0 || raw.Length == 0)
                return "sun";
            return "unknown";
        }

        public static bool IsWet(string? weatherKey)
        {
            string key = Normalize(weatherKey);
            return key == "rain" || key == "storm";
        }

        public static int DaysLeftInSeason(int day)
        {
            return Math.Max(0, 28 - Math.Max(1, Math.Min(28, day)));
        }

        public static double EnergyRatio(DiaryDay day)
        {
            return day.EnergyMax > 0
                ? Math.Max(0d, Math.Min(1d, (double)Math.Max(0, day.EnergyEnd) / day.EnergyMax))
                : 1d;
        }

        public static DiaryMood Mood(DiaryDay day)
        {
            if (day.Net < 0)
                return DiaryMood.Hard;
            if (day.Net == 0)
                return DiaryMood.Quiet;
            if (IsWet(day.Weather) && EnergyRatio(day) >= 0.25d)
                return DiaryMood.Great;
            return day.Net >= 1000 ? DiaryMood.Great : DiaryMood.Good;
        }

        public static string MoodKey(DiaryMood mood) => "mood." + mood.ToString().ToLowerInvariant();

        /// <summary>Builds the sentences for one finished day.</summary>
        /// <param name="day">The finished day.</param>
        /// <param name="categoryName">Translates a stable category key into the current language.</param>
        public static IReadOnlyList<DiarySentence> Compose(
            DiaryDay day,
            Func<string, string> categoryName,
            bool showShipping = true,
            bool showEnergy = true)
        {
            var lines = new List<DiarySentence>
            {
                new DiarySentence("line.open." + Normalize(day.Weather), day.Label)
            };

            if (day.Net > 0)
                lines.Add(new DiarySentence("line.money.positive", day.Net, day.Earned));
            else if (day.Net < 0)
                lines.Add(new DiarySentence("line.money.negative", Math.Abs(day.Net), day.Earned));
            else
                lines.Add(new DiarySentence("line.money.flat", day.Earned));

            if (showShipping && day.ShippedValue > 0)
                lines.Add(new DiarySentence("line.shipping", categoryName(day.TopCategory), day.ShippedValue, day.ShippedCount));

            double energy = EnergyRatio(day);
            if (showEnergy)
            {
                if (energy >= 0.5d)
                    lines.Add(new DiarySentence("line.energy.high", day.EnergyEnd, day.EnergyMax));
                else if (energy >= 0.2d)
                    lines.Add(new DiarySentence("line.energy.mid", day.EnergyEnd, day.EnergyMax));
                else
                    lines.Add(new DiarySentence("line.energy.low", day.EnergyEnd, day.EnergyMax));
            }

            int left = DaysLeftInSeason(day.Day);
            if (left <= 3)
                lines.Add(new DiarySentence("line.season.end", left, SeasonNames.Get(day.Season)));

            return lines;
        }
    }
}

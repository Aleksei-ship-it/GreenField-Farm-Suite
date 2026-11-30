using System;

namespace GreenField.Diary.Core
{
    /// <summary>Stable season indexes, independent of the game's current language.</summary>
    public static class SeasonNames
    {
        private static readonly string[] Names = { "Spring", "Summer", "Fall", "Winter" };

        public static int FromGameValue(string? value)
        {
            return (value ?? string.Empty).ToLowerInvariant() switch
            {
                "spring" => 0,
                "summer" => 1,
                "fall" => 2,
                "autumn" => 2,
                "winter" => 3,
                _ => 0
            };
        }

        public static string Get(int index) => Names[Math.Max(0, Math.Min(3, index))];
    }
}

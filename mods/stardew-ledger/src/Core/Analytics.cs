using System;
using System.Collections.Generic;
using System.Linq;
using GreenField.Ledger.Models;

namespace GreenField.Ledger.Core
{
    /// <summary>
    /// Pure analytics. Deliberately free of SMAPI and game references so it can be unit-tested.
    /// </summary>
    public static class Analytics
    {
        /// <summary>Returns the last <paramref name="count"/> records, oldest first.</summary>
        public static IReadOnlyList<DayRecord> TakeLast(IReadOnlyList<DayRecord> days, int count)
        {
            if (days is null)
                throw new ArgumentNullException(nameof(days));
            if (count <= 0 || days.Count == 0)
                return Array.Empty<DayRecord>();

            int skip = Math.Max(0, days.Count - count);
            return days.Skip(skip).ToArray();
        }

        /// <summary>Sum of the wallet change over the last <paramref name="count"/> days.</summary>
        public static long SumNet(IReadOnlyList<DayRecord> days, int count)
        {
            return TakeLast(days, count).Sum(day => day.Net);
        }

        /// <summary>Average wallet change per day over the window.</summary>
        public static double AverageNet(IReadOnlyList<DayRecord> days, int count)
        {
            IReadOnlyList<DayRecord> window = TakeLast(days, count);
            return window.Count == 0 ? 0d : window.Average(day => day.Net);
        }

        /// <summary>The most profitable day in the window, or null when empty.</summary>
        public static DayRecord? BestDay(IReadOnlyList<DayRecord> days, int count)
        {
            return TakeLast(days, count)
                .OrderByDescending(day => day.Net)
                .ThenByDescending(day => day.Day)
                .FirstOrDefault();
        }

        /// <summary>
        /// Number of consecutive days at the end of the history with a positive wallet change.
        /// </summary>
        public static int ProfitableStreak(IReadOnlyList<DayRecord> days)
        {
            if (days is null || days.Count == 0)
                return 0;

            int streak = 0;
            for (int i = days.Count - 1; i >= 0 && days[i].Net > 0; i--)
                streak++;
            return streak;
        }

        /// <summary>Extrapolated net for a 28-day month from the current average.</summary>
        public static long MonthlyPace(IReadOnlyList<DayRecord> days, int count)
        {
            return (long)Math.Round(AverageNet(days, count) * 28d, MidpointRounding.AwayFromZero);
        }

        /// <summary>Shipped item counts for the most recent day that has any.</summary>
        public static IReadOnlyDictionary<string, int> LatestShipment(IReadOnlyList<DayRecord> days)
        {
            if (days is null)
                return new Dictionary<string, int>();

            for (int i = days.Count - 1; i >= 0; i--)
            {
                if (days[i].Shipped.Count > 0)
                    return days[i].Shipped;
            }
            return new Dictionary<string, int>();
        }

        /// <summary>Estimated shipping value for the most recent day that has any.</summary>
        public static IReadOnlyDictionary<string, long> LatestShippedValue(IReadOnlyList<DayRecord> days)
        {
            if (days is null)
                return new Dictionary<string, long>();

            for (int i = days.Count - 1; i >= 0; i--)
            {
                if (days[i].ShippedValue is { Count: > 0 })
                    return days[i].ShippedValue;
            }
            return new Dictionary<string, long>();
        }

        /// <summary>Net wallet change inside one season of one year.</summary>
        public static long SeasonNet(IReadOnlyList<DayRecord> days, int year, int season)
        {
            if (days is null)
                return 0L;

            return days.Where(day => day.Year == year && day.Season == season).Sum(day => day.Net);
        }

        /// <summary>Progress toward a goal, clamped to the range 0..1.</summary>
        public static double GoalProgress(long current, long goal)
        {
            if (goal <= 0 || current <= 0)
                return 0d;

            return Math.Min(1d, (double)current / goal);
        }

        /// <summary>The category with the highest estimated value, or null when empty.</summary>
        public static KeyValuePair<string, long>? TopCategory(IReadOnlyDictionary<string, long> values)
        {
            if (values is null || values.Count == 0)
                return null;

            return values.OrderByDescending(pair => pair.Value).First();
        }

        /// <summary>Total estimated shipping value over the last <paramref name="count"/> days.</summary>
        public static long TotalShippedValue(IReadOnlyList<DayRecord> days, int count)
        {
            return TakeLast(days, count).Sum(day => day.ShippedValue is null ? 0L : day.ShippedValue.Values.Sum());
        }
    }
}

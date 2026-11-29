using System;
using System.Collections.Generic;
using GreenField.Ledger.Core;
using GreenField.Ledger.Models;

namespace GreenField.Ledger.Tests
{
    /// <summary>
    /// Dependency-free test runner for the pure analytics layer.
    /// Run with: dotnet run --project tests/tests.csproj
    /// </summary>
    internal static class Program
    {
        private static int _passed;
        private static int _failed;

        private static int Main()
        {
            Run("TakeLast returns the newest records in order", () =>
            {
                DayRecord[] days = Days((1, 10), (2, -5), (3, 20));
                IReadOnlyList<DayRecord> window = Analytics.TakeLast(days, 2);
                Equal(2, window.Count);
                Equal(2, window[0].Day);
                Equal(3, window[1].Day);
            });

            Run("TakeLast handles empty and invalid windows", () =>
            {
                Equal(0, Analytics.TakeLast(Array.Empty<DayRecord>(), 5).Count);
                Equal(0, Analytics.TakeLast(Days((1, 0)), 0).Count);
                Equal(0, Analytics.TakeLast(Days((1, 0)), -3).Count);
            });

            Run("SumNet and AverageNet use only the window", () =>
            {
                DayRecord[] days = Days((1, 10), (2, -5), (3, 20));
                Equal(15, Analytics.SumNet(days, 2));
                True(Math.Abs(Analytics.AverageNet(days, 2) - 7.5) < 0.001);
                Equal(0d, Analytics.AverageNet(Array.Empty<DayRecord>(), 7));
            });

            Run("BestDay picks the highest net and breaks ties by day", () =>
            {
                DayRecord? best = Analytics.BestDay(Days((1, 50), (2, 50), (3, 10)), 3);
                True(best is not null);
                Equal(2, best!.Day);
                True(Analytics.BestDay(Array.Empty<DayRecord>(), 3) is null);
            });

            Run("ProfitableStreak counts only consecutive positive days at the end", () =>
            {
                Equal(3, Analytics.ProfitableStreak(Days((1, 5), (2, 1), (3, 7))));
                Equal(1, Analytics.ProfitableStreak(Days((1, 5), (2, 0), (3, 7))));
                Equal(0, Analytics.ProfitableStreak(Days((1, 5), (2, 0), (3, -1))));
                Equal(2, Analytics.ProfitableStreak(Days((1, -1), (2, 4), (3, 9))));
                Equal(0, Analytics.ProfitableStreak(Array.Empty<DayRecord>()));
            });

            Run("MonthlyPace extrapolates the average to 28 days", () =>
            {
                Equal(280, Analytics.MonthlyPace(Days((1, 10)), 1));
                Equal(0, Analytics.MonthlyPace(Array.Empty<DayRecord>(), 7));
            });

            Run("LatestShipment skips days with an empty shipping bin", () =>
            {
                var days = Days((1, 0), (2, 0));
                days[1].Shipped["crops"] = 12;
                IReadOnlyDictionary<string, int> shipment = Analytics.LatestShipment(days);
                Equal(1, shipment.Count);
                Equal(12, shipment["crops"]);
                Equal(0, Analytics.LatestShipment(Days((1, 0))).Count);
            });

            Run("SeasonNames parses game values and formats indexes", () =>
            {
                Equal(0, SeasonNames.FromGameValue("spring"));
                Equal(1, SeasonNames.FromGameValue("Summer"));
                Equal(2, SeasonNames.FromGameValue("fall"));
                Equal(2, SeasonNames.FromGameValue("autumn"));
                Equal(3, SeasonNames.FromGameValue("winter"));
                Equal("Fall", SeasonNames.Get(2));
                Equal("Spring", SeasonNames.Get(99));
            });

            Run("CategoryMapper returns stable keys", () =>
            {
                Equal("crops", CategoryMapper.Map(-4));
                Equal("artisan", CategoryMapper.Map(-17));
                Equal("other", CategoryMapper.Map(12345));
            });

            Run("DayRecord.Net is derived from the wallet", () =>
            {
                Equal(35, Days((1, 0), (2, 35))[1].Net);
                Equal("Spring 2", Days((1, 0), (2, 35))[1].Label);
            });

            Run("SeasonNet filters by year and season", () =>
            {
                DayRecord[] days = Days((1, 10), (2, 20), (3, 5));
                days[2].Season = 1;
                days[2].Year = 2;
                Equal(30, Analytics.SeasonNet(days, 1, 0));
                Equal(5, Analytics.SeasonNet(days, 2, 1));
                Equal(0, Analytics.SeasonNet(days, 3, 0));
            });

            Run("GoalProgress clamps to 0..1 and handles disabled goals", () =>
            {
                Equal(0.5d, Analytics.GoalProgress(500, 1000));
                Equal(1d, Analytics.GoalProgress(5000, 1000));
                Equal(0d, Analytics.GoalProgress(-100, 1000));
                Equal(0d, Analytics.GoalProgress(100, 0));
            });

            Run("LatestShippedValue and TopCategory pick the richest category", () =>
            {
                DayRecord[] days = Days((1, 0), (2, 0));
                days[1].ShippedValue["crops"] = 1200;
                days[1].ShippedValue["fish"] = 3400;
                IReadOnlyDictionary<string, long> values = Analytics.LatestShippedValue(days);
                Equal(2, values.Count);
                KeyValuePair<string, long>? top = Analytics.TopCategory(values);
                True(top is not null);
                Equal("fish", top!.Value.Key);
                True(Analytics.TopCategory(new Dictionary<string, long>()) is null);
            });

            Run("TotalShippedValue sums only the requested window", () =>
            {
                DayRecord[] days = Days((1, 0), (2, 0), (3, 0));
                days[0].ShippedValue["crops"] = 500;
                days[1].ShippedValue["fish"] = 700;
                days[2].ShippedValue["artisan"] = 900;
                Equal(1600, Analytics.TotalShippedValue(days, 2));
                Equal(2100, Analytics.TotalShippedValue(days, 10));
            });

            Console.WriteLine();
            Console.WriteLine($"Passed: {_passed}, failed: {_failed}");
            return _failed == 0 ? 0 : 1;
        }

        private static DayRecord[] Days(params (int day, long net)[] values)
        {
            var result = new DayRecord[values.Length];
            for (int i = 0; i < values.Length; i++)
            {
                long net = values[i].net;
                result[i] = new DayRecord
                {
                    Year = 1,
                    Season = 0,
                    Day = values[i].day,
                    WalletStart = 100,
                    WalletEnd = 100 + net
                };
            }
            return result;
        }

        private static void Run(string name, Action test)
        {
            try
            {
                test();
                _passed++;
                Console.WriteLine($"  PASS  {name}");
            }
            catch (Exception ex)
            {
                _failed++;
                Console.WriteLine($"  FAIL  {name}: {ex.Message}");
            }
        }

        private static void Equal<T>(T expected, T actual)
        {
            if (!EqualityComparer<T>.Default.Equals(expected, actual))
                throw new InvalidOperationException($"expected {expected}, got {actual}");
        }

        private static void True(bool condition)
        {
            if (!condition)
                throw new InvalidOperationException("condition was false");
        }
    }
}

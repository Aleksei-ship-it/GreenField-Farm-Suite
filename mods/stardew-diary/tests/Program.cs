using System;
using System.Collections.Generic;
using System.Linq;
using GreenField.Diary.Core;
using GreenField.Diary.Models;

namespace GreenField.Diary.Tests
{
    /// <summary>
    /// Dependency-free test runner for the pure diary rules.
    /// Run with: dotnet run --project tests/tests.csproj
    /// </summary>
    internal static class Program
    {
        private static int _passed;
        private static int _failed;

        private static int Main()
        {
            Run("Normalize recognises weather aliases and empty values", () =>
            {
                Equal("rain", DiaryComposer.Normalize("Rain"));
                Equal("storm", DiaryComposer.Normalize("storm"));
                Equal("snow", DiaryComposer.Normalize("snow"));
                Equal("sun", DiaryComposer.Normalize("sunny"));
                Equal("sun", DiaryComposer.Normalize(null));
                Equal("unknown", DiaryComposer.Normalize("wedding"));
            });

            Run("IsWet covers rain and storm only", () =>
            {
                True(DiaryComposer.IsWet("rain"));
                True(DiaryComposer.IsWet("storm"));
                True(!DiaryComposer.IsWet("sun"));
                True(!DiaryComposer.IsWet("snow"));
            });

            Run("DaysLeftInSeason clamps to 0..27", () =>
            {
                Equal(27, DiaryComposer.DaysLeftInSeason(1));
                Equal(25, DiaryComposer.DaysLeftInSeason(3));
                Equal(0, DiaryComposer.DaysLeftInSeason(28));
                Equal(27, DiaryComposer.DaysLeftInSeason(-5));
                Equal(0, DiaryComposer.DaysLeftInSeason(99));
            });

            Run("EnergyRatio clamps to 0..1 and handles missing maximum", () =>
            {
                True(Math.Abs(DiaryComposer.EnergyRatio(new DiaryDay { EnergyEnd = 50, EnergyMax = 100 }) - 0.5d) < 0.0001);
                Equal(0d, DiaryComposer.EnergyRatio(new DiaryDay { EnergyEnd = -5, EnergyMax = 100 }));
                Equal(1d, DiaryComposer.EnergyRatio(new DiaryDay { EnergyEnd = 500, EnergyMax = 100 }));
                Equal(1d, DiaryComposer.EnergyRatio(new DiaryDay { EnergyEnd = 0, EnergyMax = 0 }));
            });

            Run("Mood marks loss, flat days, effort and strong profit", () =>
            {
                Equal(DiaryMood.Hard, DiaryComposer.Mood(new DiaryDay { Net = -1 }));
                Equal(DiaryMood.Quiet, DiaryComposer.Mood(new DiaryDay { Net = 0 }));
                Equal(DiaryMood.Good, DiaryComposer.Mood(new DiaryDay { Net = 500, Weather = "sun" }));
                Equal(DiaryMood.Great, DiaryComposer.Mood(new DiaryDay { Net = 1200, Weather = "sun" }));
                Equal(DiaryMood.Great, DiaryComposer.Mood(new DiaryDay { Net = 10, Weather = "rain", EnergyEnd = 50, EnergyMax = 100 }));
            });

            Run("MoodKey matches i18n keys", () =>
            {
                Equal("mood.great", DiaryComposer.MoodKey(DiaryMood.Great));
                Equal("mood.hard", DiaryComposer.MoodKey(DiaryMood.Hard));
                Equal("mood.quiet", DiaryComposer.MoodKey(DiaryMood.Quiet));
            });

            Run("Compose always opens with weather and money lines", () =>
            {
                IReadOnlyList<DiarySentence> lines = DiaryComposer.Compose(
                    Day(net: 300, weather: "rain"), key => key);
                Equal("line.open.rain", lines[0].Key);
                Equal("line.money.positive", lines[1].Key);
                True(lines.Any(line => line.Key == "line.shipping"));
            });

            Run("Compose uses negative and flat money lines correctly", () =>
            {
                Equal("line.money.negative", DiaryComposer.Compose(Day(net: -40), key => key)[1].Key);
                Equal("line.money.flat", DiaryComposer.Compose(Day(net: 0), key => key)[1].Key);
            });

            Run("Compose picks the energy line relative to stamina", () =>
            {
                True(DiaryComposer.Compose(Day(energy: 90), key => key).Any(line => line.Key == "line.energy.high"));
                True(DiaryComposer.Compose(Day(energy: 30), key => key).Any(line => line.Key == "line.energy.mid"));
                True(DiaryComposer.Compose(Day(energy: 5), key => key).Any(line => line.Key == "line.energy.low"));
            });

            Run("Compose adds a season note near the end", () =>
            {
                DiaryDay day = Day(net: 10);
                day.Day = 27;
                IReadOnlyList<DiarySentence> lines = DiaryComposer.Compose(day, key => key);
                DiarySentence note = lines.Single(line => line.Key == "line.season.end");
                Equal(1, note.Args[0]);
                Equal("Spring", note.Args[1]);
                True(!DiaryComposer.Compose(Day(net: 10), key => key).Any(line => line.Key == "line.season.end"));
            });

            Run("Compose respects shipping and energy visibility flags", () =>
            {
                IReadOnlyList<DiarySentence> hidden = DiaryComposer.Compose(
                    Day(energy: 90), key => key, showShipping: false, showEnergy: false);
                True(!hidden.Any(line => line.Key == "line.shipping"));
                True(!hidden.Any(line => line.Key.StartsWith("line.energy.", StringComparison.Ordinal)));
            });

            Run("Compose translates category keys, not stored display names", () =>
            {
                DiaryDay day = Day(net: 10);
                day.TopCategory = "artisan";
                IReadOnlyList<DiarySentence> lines = DiaryComposer.Compose(day, key => "[" + key + "]");
                DiarySentence shipping = lines.Single(line => line.Key == "line.shipping");
                Equal("[artisan]", shipping.Args[0]);
                Equal(1200L, shipping.Args[1]);
                Equal(3, shipping.Args[2]);
            });

            Run("SeasonNames and CategoryMapper return stable keys", () =>
            {
                Equal(0, SeasonNames.FromGameValue("spring"));
                Equal(2, SeasonNames.FromGameValue("autumn"));
                Equal("Winter", SeasonNames.Get(3));
                Equal("crops", CategoryMapper.Map(-4));
                Equal("other", CategoryMapper.Map(0));
                True(CategoryMapper.KnownKeys.Contains("fish"));
            });

            Run("DiaryDay label and save data are deterministic", () =>
            {
                DiaryDay day = Day(net: 10);
                Equal("Spring 12, Y2", day.Label);
                var data = new DiarySaveData { Days = new List<DiaryDay> { day } };
                Equal(1, data.Version);
                Equal(1, data.Days.Count);
            });

            Console.WriteLine($"\n{_passed} passed, {_failed} failed");
            return _failed == 0 ? 0 : 1;
        }

        private static DiaryDay Day(int net = 100, string weather = "sun", int energy = 70)
        {
            return new DiaryDay
            {
                Year = 2,
                Season = 0,
                Day = 12,
                Weather = weather,
                Net = net,
                Earned = Math.Max(0, net),
                EnergyEnd = energy,
                EnergyMax = 100,
                TopCategory = "crops",
                ShippedValue = 1200,
                ShippedCount = 3
            };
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

using System.Collections.Generic;

namespace FishingAlmanac.Core;

/// <summary>
/// A read-only photograph of the current fishing moment. No Terraria types are stored here.
/// </summary>
public sealed class ConditionsSnapshot
{
    public int Weather;
    public int Part;
    public int Moon;
    public int Biome;
    public int Minute;
    public int Power;
    public string Bait = "";
    public string Pole = "";

    public int Score => AlmanacMath.Score(Weather, Part, Moon);

    public IReadOnlyList<string> Lines(bool russian)
    {
        string weather = Texts.Get("weather." + AlmanacMath.Clamp(Weather, 0, 2), russian);
        string part = Texts.Get("part." + AlmanacMath.Clamp(Part, 0, 1), russian);
        string moon = Texts.Get("moon." + ((Moon % 8 + 8) % 8), russian);
        string biome = Texts.Get("biome." + AlmanacMath.Clamp(Biome, 0, 7), russian);
        string bait = string.IsNullOrWhiteSpace(Bait) ? Texts.Get("label.none", russian) : Bait;
        string pole = string.IsNullOrWhiteSpace(Pole) ? Texts.Get("label.unknown", russian) : Pole;

        return new[]
        {
            Texts.Get("label.weather", russian) + ":  " + weather,
            Texts.Get("label.sky", russian) + ":  " + part + "  " + AlmanacMath.MinuteToClock(Minute),
            Texts.Get("label.moon", russian) + ":  " + moon,
            Texts.Get("label.biome", russian) + ":  " + biome,
            Texts.Get("label.bait", russian) + ":  " + bait,
            Texts.Get("label.power", russian) + ":  " + Power + "   (" + pole + ")",
            Texts.Get("label.score", russian) + ":  " + Score + " / 100",
        };
    }

    public IReadOnlyList<string> ForecastRows(bool russian, int slots = 6, int step = 30)
    {
        var rows = new List<string>();
        for (int i = 0; i < slots; i++)
        {
            int minute = AlmanacMath.Clamp(Minute + i * step, 0, AlmanacMath.MinutePerDay - 1);
            int score = AlmanacMath.ForecastScore(Minute, Weather, Moon, i, step);
            string mood = Texts.Get(AlmanacMath.MoodKey(AlmanacMath.Mood(score)), russian);
            rows.Add(AlmanacMath.MinuteToClock(minute) + "   " + mood + "   " + score);
        }

        return rows;
    }
}


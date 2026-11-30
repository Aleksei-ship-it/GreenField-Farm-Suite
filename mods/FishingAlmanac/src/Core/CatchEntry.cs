using System;

namespace FishingAlmanac.Core;

/// <summary>
/// One recorded catch. Stored in save data as a delimiter-separated line with only stable
/// primitives, so switching language or updating the mod cannot corrupt old records.
/// </summary>
public sealed class CatchEntry
{
    private const char Sep = '\u001f';

    public string Name = "";
    public string Bait = "";
    public int Power;
    public int Moon;
    public int Weather;
    public int Part;
    public int Biome;
    public int Minute;

    public string Encode()
    {
        return string.Join(Sep,
            Name ?? "",
            Bait ?? "",
            Power.ToString(),
            Moon.ToString(),
            Weather.ToString(),
            Part.ToString(),
            Biome.ToString(),
            Minute.ToString());
    }

    public static CatchEntry Decode(string line)
    {
        if (string.IsNullOrEmpty(line))
            return null;

        string[] f = line.Split(Sep);
        if (f.Length < 8)
            return null;

        return new CatchEntry
        {
            Name = f[0],
            Bait = f[1],
            Power = AlmanacMath.SafeInt(f[2]),
            Moon = AlmanacMath.SafeInt(f[3]),
            Weather = AlmanacMath.SafeInt(f[4]),
            Part = AlmanacMath.SafeInt(f[5]),
            Biome = AlmanacMath.SafeInt(f[6]),
            Minute = AlmanacMath.SafeInt(f[7]),
        };
    }

    public string Short(bool russian)
    {
        string name = string.IsNullOrWhiteSpace(Name) ? Texts.Get("label.unknown", russian) : Name;
        string weather = Texts.Get("weather." + AlmanacMath.Clamp(Weather, 0, 2), russian);
        string biome = Texts.Get("biome." + AlmanacMath.Clamp(Biome, 0, 7), russian);
        return AlmanacMath.MinuteToClock(Minute) + "  " + name + "  -  " + weather + " / " + biome;
    }

    public string Describe(bool russian)
    {
        string clock = AlmanacMath.MinuteToClock(Minute);
        string weather = Texts.Get("weather." + AlmanacMath.Clamp(Weather, 0, 2), russian);
        string part = Texts.Get("part." + AlmanacMath.Clamp(Part, 0, 1), russian);
        string moon = Texts.Get("moon." + ((Moon % 8 + 8) % 8), russian);
        string biome = Texts.Get("biome." + AlmanacMath.Clamp(Biome, 0, 7), russian);
        string name = string.IsNullOrWhiteSpace(Name) ? Texts.Get("label.unknown", russian) : Name;
        string bait = string.IsNullOrWhiteSpace(Bait) ? Texts.Get("label.none", russian) : Bait;

        return Texts.Get("label.caught", russian) + ": " + name + "\n"
            + Texts.Get("label.bait", russian) + ": " + bait + "\n"
            + Texts.Get("label.power", russian) + ": " + Power + "\n"
            + clock + "  /  " + weather + "  /  " + part + "\n"
            + moon + "  /  " + biome;
    }

    public string Signature()
    {
        return Name + "|" + Minute + "|" + Weather + "|" + Part + "|" + Biome + "|" + Power;
    }
}


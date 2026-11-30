using FishingAlmanac.Core;

int passed = 0;
var failures = new List<string>();

void Check(string name, bool condition)
{
    if (condition)
        passed++;
    else
        failures.Add(name);
}

void Eq<T>(string name, T expected, T actual)
{
    Check(name + " (expected " + expected + ", got " + actual + ")", Equals(expected, actual));
}

// AlmanacMath
Eq("moon full bonus", 6, AlmanacMath.MoonBonus(0));
Eq("moon new bonus", -4, AlmanacMath.MoonBonus(4));
Eq("moon wraps forward", 6, AlmanacMath.MoonBonus(8));
Eq("moon wraps backward", -4, AlmanacMath.MoonBonus(-4));
Eq("rain bonus", 12, AlmanacMath.WeatherBonus(1));
Eq("storm bonus", 6, AlmanacMath.WeatherBonus(2));
Eq("clear bonus", 0, AlmanacMath.WeatherBonus(99));
Eq("night bonus", 6, AlmanacMath.PartBonus(1));
Eq("day bonus", 0, AlmanacMath.PartBonus(0));
Eq("score clear day full moon", 46, AlmanacMath.Score(0, 0, 0));
Eq("score rain night full moon", 64, AlmanacMath.Score(1, 1, 0));
Eq("clamp low", 0, AlmanacMath.Clamp(-9, 0, 100));
Eq("clamp high", 100, AlmanacMath.Clamp(999, 0, 100));
Check("score in range", AlmanacMath.Score(-9, 0, 4) >= 0 && AlmanacMath.Score(99, 1, 0) <= 100);
Eq("mood best", 0, AlmanacMath.Mood(64));
Eq("mood good", 1, AlmanacMath.Mood(48));
Eq("mood quiet", 2, AlmanacMath.Mood(40));
Eq("mood slow", 3, AlmanacMath.Mood(20));
Eq("mood key best", "forecast.best", AlmanacMath.MoodKey(0));
Eq("mood key slow", "forecast.slow", AlmanacMath.MoodKey(3));
Eq("minute day start", 0, AlmanacMath.ToMinute(0, true));
Eq("minute day end", 899, AlmanacMath.ToMinute(53999, true));
Eq("minute night start", 900, AlmanacMath.ToMinute(0, false));
Eq("minute night end", 1439, AlmanacMath.ToMinute(32399, false));
Eq("negative time clamps", 0, AlmanacMath.ToMinute(-100, true));
Eq("clock 00:00", "00:00", AlmanacMath.MinuteToClock(0));
Eq("clock 14:35", "14:35", AlmanacMath.MinuteToClock(875));
Eq("clock 23:59", "23:59", AlmanacMath.MinuteToClock(1439));
Eq("clock clamps", "00:00", AlmanacMath.MinuteToClock(-5));
Check("forecast crosses into night", AlmanacMath.ForecastScore(880, 0, 0, 1) == AlmanacMath.Score(0, 1, 0));
Check("forecast stays in day", AlmanacMath.ForecastScore(100, 0, 0, 1) == AlmanacMath.Score(0, 0, 0));
Eq("safe int", 17, AlmanacMath.SafeInt("17"));
Eq("safe int fallback", 0, AlmanacMath.SafeInt("nope"));

// CatchEntry
var entry = new CatchEntry
{
    Name = "Лосось",
    Bait = "Червь",
    Power = 42,
    Moon = 5,
    Weather = 1,
    Part = 1,
    Biome = 3,
    Minute = 775,
};
string encoded = entry.Encode();
Check("encode has no newline", !encoded.Contains("\n") && !encoded.Contains("\r"));
CatchEntry decoded = CatchEntry.Decode(encoded);
Check("decode not null", decoded != null);
Eq("decode name", "Лосось", decoded.Name);
Eq("decode bait", "Червь", decoded.Bait);
Eq("decode power", 42, decoded.Power);
Eq("decode moon", 5, decoded.Moon);
Eq("decode weather", 1, decoded.Weather);
Eq("decode part", 1, decoded.Part);
Eq("decode biome", 3, decoded.Biome);
Eq("decode minute", 775, decoded.Minute);
Eq("encode is stable", encoded, decoded.Encode());
Check("empty line decodes to null", CatchEntry.Decode("") == null);
Check("broken line decodes to null", CatchEntry.Decode("only\x1ffour\x1ffields") == null);
CatchEntry tolerant = CatchEntry.Decode(string.Join('\x1f', "Fish", "", "x", "0", "0", "0", "0", "0"));
Eq("tolerant bad int", 0, tolerant.Power);
Check("short EN has clock", decoded.Short(false).StartsWith("12:55"));
Check("short RU has weather", decoded.Short(true).Contains("Дождь"));
Check("describe RU has bait", decoded.Describe(true).Contains("Червь"));
Eq("signature stable", decoded.Signature(), entry.Signature());

// Texts
Check("text keys exist", Texts.Keys.Count >= 50);
foreach (string key in Texts.Keys)
{
    string en = Texts.Get(key, false);
    string ru = Texts.Get(key, true);
    Check("EN text " + key, !string.IsNullOrWhiteSpace(en) && en != key);
    Check("RU text " + key, !string.IsNullOrWhiteSpace(ru) && ru != key);
}
Eq("unknown key falls back", "missing.key", Texts.Get("missing.key", false));
Check("ru culture detected", Texts.IsRussian("ru-RUS"));
Check("ru lowercase detected", Texts.IsRussian("ru"));
Check("en culture not russian", !Texts.IsRussian("en-US"));
Check("null culture is not russian", !Texts.IsRussian(null));

// ConditionsSnapshot
var snapshot = new ConditionsSnapshot
{
    Weather = 1,
    Part = 1,
    Moon = 0,
    Biome = 3,
    Minute = 900,
    Power = 77,
    Bait = "Блесна",
    Pole = "Удилище",
};
Eq("snapshot score", 64, snapshot.Score);
Eq("snapshot lines count", 7, snapshot.Lines(true).Count);
Check("snapshot RU weather", snapshot.Lines(true)[0].Contains("Дождь"));
Check("snapshot EN weather", snapshot.Lines(false)[0].Contains("Rain"));
Eq("forecast rows", 6, snapshot.ForecastRows(true).Count);
Check("forecast first row clock", snapshot.ForecastRows(false)[0].StartsWith("15:00"));
Check("forecast note separate", Texts.Get("forecast.note", true).Contains("не меняет"));
var emptySnapshot = new ConditionsSnapshot();
Check("empty bait label RU", emptySnapshot.Lines(true)[4].Contains("без наживки"));
Eq("empty snapshot score", 46, emptySnapshot.Score);

Console.WriteLine("PASSED=" + passed);
foreach (string failure in failures)
    Console.WriteLine("FAIL " + failure);
Console.WriteLine(failures.Count == 0 ? "ALL OK" : "FAILED=" + failures.Count);
return failures.Count == 0 ? 0 : 1;


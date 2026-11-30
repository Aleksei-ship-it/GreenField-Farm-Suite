using System;
using System.Collections.Generic;
using System.Text;
using FishingAlmanac.Core;
using FishingAlmanac.UI;
using Microsoft.Xna.Framework;
using Terraria;
using AdvancedPopupRequestType = Terraria.AdvancedPopupRequest;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;
using Terraria.UI;

namespace FishingAlmanac;

/// <summary>
/// Read-only observer. It listens to fishing hooks and saves notes in its own TagCompound,
/// but never changes rolls, loot, weather, inventory, money or the world.
/// </summary>
public sealed class AlmanacPlayer : ModPlayer
{
    private readonly List<CatchEntry> entries = new();
    private ConditionsSnapshot last = new();
    private string lastSignature = "";
    private int lastTick = -10000;

    public IReadOnlyList<CatchEntry> Entries => entries;
    public ConditionsSnapshot Current => last;

    private AlmanacConfig Config => ModContent.GetInstance<AlmanacConfig>();

    public override void Initialize()
    {
        entries.Clear();
        last = new ConditionsSnapshot();
        lastSignature = "";
        lastTick = -10000;
    }

    public override void OnEnterWorld()
    {
        if (Player == Main.LocalPlayer)
            CaptureCurrent();
    }

    public override void ProcessTriggers(TriggersSet triggersSet)
    {
        if (!Main.PlayerLoaded || Player != Main.LocalPlayer)
            return;

        if (FishingAlmanac.OpenBookKey != null && FishingAlmanac.OpenBookKey.JustPressed)
            OpenBook(0, 0);
        else if (FishingAlmanac.OpenWindowKey != null && FishingAlmanac.OpenWindowKey.JustPressed)
            OpenBook(1, 0);
        else if (FishingAlmanac.PostcardKey != null && FishingAlmanac.PostcardKey.JustPressed)
            OpenPostcard();
    }

    /// <summary>Observation only: the ref FishingAttempt is left untouched.</summary>
    public override void ModifyFishingAttempt(ref FishingAttempt attempt)
    {
        Capture(attempt);
    }

    /// <summary>Observation only: none of the ref values are written to.</summary>
    public override void CatchFish(
        FishingAttempt attempt,
        ref int itemDrop,
        ref int npcSpawn,
        ref AdvancedPopupRequestType sonar,
        ref Vector2 sonarPosition)
    {
        if (Player != Main.LocalPlayer)
            return;

        int item = itemDrop > 0 ? itemDrop : attempt.rolledItemDrop;
        int npc = npcSpawn > 0 ? npcSpawn : attempt.rolledEnemySpawn;
        if (item <= 0 && npc <= 0)
            return;

        string name = item > 0 ? Lang.GetItemNameValue(item) : Lang.GetNPCNameValue(npc);
        if (string.IsNullOrWhiteSpace(name))
            return;

        if (last.Minute == 0 && string.IsNullOrEmpty(last.Bait))
            Capture(attempt);

        var entry = new CatchEntry
        {
            Name = name,
            Bait = last.Bait,
            Power = last.Power > 0 ? last.Power : attempt.fishingLevel,
            Moon = last.Moon,
            Weather = last.Weather,
            Part = last.Part,
            Biome = last.Biome,
            Minute = last.Minute,
        };

        string signature = entry.Signature();
        int now = Environment.TickCount;
        if (signature == lastSignature && now - lastTick < 2500)
            return;

        entries.Insert(0, entry);
        int max = Config == null ? 24 : AlmanacMath.Clamp(Config.MaxEntries, 8, 60);
        while (entries.Count > max)
            entries.RemoveAt(entries.Count - 1);

        lastSignature = signature;
        lastTick = now;
    }

    public override void SaveData(TagCompound tag)
    {
        var lines = new List<string>(entries.Count);
        foreach (CatchEntry entry in entries)
            lines.Add(entry.Encode());

        tag.Set("entries", lines);
    }

    public override void LoadData(TagCompound tag)
    {
        entries.Clear();
        if (!tag.ContainsKey("entries"))
            return;

        IList<string> lines = tag.GetList<string>("entries");
        if (lines == null)
            return;

        foreach (string line in lines)
        {
            CatchEntry entry = CatchEntry.Decode(line);
            if (entry != null)
                entries.Add(entry);
        }

        while (entries.Count > 60)
            entries.RemoveAt(entries.Count - 1);
    }

    public void OpenBook(int tab = 0, int offset = 0)
    {
        if (!Main.PlayerLoaded || Player != Main.LocalPlayer)
            return;

        CaptureCurrent();
        IngameFancyUI.OpenUIState(new AlmanacBookState(this, AlmanacMath.Clamp(tab, 0, 2), Math.Max(0, offset)));
    }

    public void OpenPostcard()
    {
        if (!Main.PlayerLoaded || Player != Main.LocalPlayer)
            return;

        CaptureCurrent();
        IngameFancyUI.OpenUIState(new AlmanacPostcardState(this));
    }

    public string Report(int count)
    {
        bool russian = Texts.IsRussian(Language.ActiveCulture?.Name);
        var text = new StringBuilder();
        text.AppendLine(Texts.Get("command.header", russian));

        if (entries.Count == 0)
        {
            text.AppendLine(Texts.Get("command.empty", russian));
            return text.ToString().TrimEnd();
        }

        int take = AlmanacMath.Clamp(count, 1, 20);
        for (int i = 0; i < entries.Count && i < take; i++)
            text.Append("  ").AppendLine(entries[i].Short(russian));

        return text.ToString().TrimEnd();
    }

    private void CaptureCurrent()
    {
        last = new ConditionsSnapshot
        {
            Weather = Main.IsItStorming ? 2 : Main.IsItRaining ? 1 : 0,
            Part = Main.dayTime ? 0 : 1,
            Moon = Main.moonPhase,
            Biome = CurrentBiome(),
            Minute = AlmanacMath.ToMinute(Main.time, Main.dayTime),
        };
    }

    private void Capture(FishingAttempt attempt)
    {
        var conditions = attempt.playerFishingConditions;
        last = new ConditionsSnapshot
        {
            Weather = Main.IsItStorming ? 2 : Main.IsItRaining ? 1 : 0,
            Part = Main.dayTime ? 0 : 1,
            Moon = Main.moonPhase,
            Biome = CurrentBiome(),
            Minute = AlmanacMath.ToMinute(Main.time, Main.dayTime),
            Power = attempt.fishingLevel,
            Bait = conditions.Bait == null ? "" : conditions.Bait.Name,
            Pole = conditions.Pole == null ? "" : conditions.Pole.Name,
        };
    }

    private int CurrentBiome()
    {
        if (Player.ZoneBeach) return 0;
        if (Player.ZoneSnow) return 1;
        if (Player.ZoneDesert || Player.ZoneUndergroundDesert) return 2;
        if (Player.ZoneJungle) return 3;
        if (Player.ZoneRockLayerHeight || Player.ZoneDirtLayerHeight) return 4;
        if (Player.ZoneSkyHeight) return 5;
        if (Player.ZoneForest) return 6;
        return 7;
    }
}


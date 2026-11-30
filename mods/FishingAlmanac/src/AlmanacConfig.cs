using Terraria.ModLoader.Config;

namespace FishingAlmanac;

/// <summary>
/// Client-side presentation settings. The almanac never changes gameplay values.
/// Labels and tooltips come from Localization/*.hjson in both English and Russian.
/// </summary>
public sealed class AlmanacConfig : ModConfig
{
    public override ConfigScope Mode => ConfigScope.ClientSide;

    [Range(8, 60)]
    public int MaxEntries { get; set; } = 24;

    [Range(0.85f, 1.15f)]
    public float TextScale { get; set; } = 1f;

    public bool CloseWithEscape { get; set; } = true;
}


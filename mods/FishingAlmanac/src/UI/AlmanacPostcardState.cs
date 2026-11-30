using System.Collections.Generic;
using FishingAlmanac.Core;
using Microsoft.Xna.Framework;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace FishingAlmanac.UI;

/// <summary>A clean card meant for a screenshot. It only displays the journal's own notes.</summary>
public sealed class AlmanacPostcardState : AlmanacUiState
{
    public AlmanacPostcardState(AlmanacPlayer player)
    {
        bool russian = Texts.IsRussian(Language.ActiveCulture?.Name);
        AlmanacConfig config = ModContent.GetInstance<AlmanacConfig>();
        float raw = config == null ? 1f : config.TextScale;
        float scale = raw < 0.85f ? 0.85f : raw > 1.15f ? 1.15f : raw;

        var panel = new UIPanel
        {
            HAlign = 0.5f,
            VAlign = 0.5f,
            BackgroundColor = new Color(24, 30, 43, 250),
            BorderColor = new Color(232, 200, 138, 255),
        };
        panel.Width.Set(720f, 0f);
        panel.Height.Set(460f, 0f);
        Append(panel);

        var card = new PageText(BuildLines(player, russian), scale * 1.02f, new Color(246, 239, 218),
            48f, 36f, 26f, 54f, 668f, 320f, 0f, 0f);
        panel.Append(card);

        panel.Append(new UiButton(Texts.Get("btn.back", russian), 32f, 398f, 180f, 42f,
            () => player.OpenBook(0, 0), scale));
        panel.Append(new UiButton(Texts.Get("btn.close", russian), 508f, 398f, 180f, 42f,
            IngameFancyUI.Close, scale));
    }

    private static IReadOnlyList<string> BuildLines(AlmanacPlayer player, bool russian)
    {
        var lines = new List<string>
        {
            Texts.Get("postcard.title", russian),
            "",
        };

        if (player.Entries.Count > 0)
            lines.Add(player.Entries[0].Short(russian));
        else
            lines.Add(Texts.Get("label.empty", russian));

        lines.Add("");
        lines.Add(Texts.Get("label.weather", russian) + ":  "
            + Texts.Get("weather." + AlmanacMath.Clamp(player.Current.Weather, 0, 2), russian));
        lines.Add(Texts.Get("label.moon", russian) + ":  "
            + Texts.Get("moon." + ((player.Current.Moon % 8 + 8) % 8), russian));
        lines.Add(Texts.Get("label.score", russian) + ":  " + player.Current.Score + " / 100");
        lines.Add("");
        lines.Add(Texts.Get("note.score", russian));

        return lines;
    }
}


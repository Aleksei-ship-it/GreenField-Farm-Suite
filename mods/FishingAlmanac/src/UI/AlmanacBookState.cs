using System.Collections.Generic;
using FishingAlmanac.Core;
using Microsoft.Xna.Framework;
using Terraria.GameContent.UI.Elements;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.UI;

namespace FishingAlmanac.UI;

/// <summary>Three-page fullscreen book: conditions, bite forecast and catch log.</summary>
public sealed class AlmanacBookState : AlmanacUiState
{
    private readonly AlmanacPlayer player;
    private readonly int tab;
    private readonly int offset;
    private readonly bool russian;
    private readonly float scale;

    public AlmanacBookState(AlmanacPlayer player, int tab, int offset)
    {
        this.player = player;
        this.tab = AlmanacMath.Clamp(tab, 0, 2);
        this.offset = offset < 0 ? 0 : offset;
        russian = Texts.IsRussian(Language.ActiveCulture?.Name);

        AlmanacConfig config = ModContent.GetInstance<AlmanacConfig>();
        float raw = config == null ? 1f : config.TextScale;
        scale = raw < 0.85f ? 0.85f : raw > 1.15f ? 1.15f : raw;

        var panel = new UIPanel
        {
            HAlign = 0.5f,
            VAlign = 0.5f,
            BackgroundColor = new Color(26, 31, 44, 248),
            BorderColor = new Color(214, 190, 136, 255),
        };
        panel.Width.Set(900f, 0f);
        panel.Height.Set(580f, 0f);
        Append(panel);

        panel.Append(new PageText(
            new[]
            {
                Texts.Get("title", russian),
                Texts.Get("subtitle", russian),
            },
            1.25f * scale,
            new Color(255, 240, 202),
            26f,
            42f,
            0f,
            10f,
            848f,
            64f,
            0f,
            0f));

        panel.Append(new UiButton(Texts.Get("tab.today", russian), 24f, 78f, 170f, 42f,
            () => player.OpenBook(0, 0), scale, tab == 0));
        panel.Append(new UiButton(Texts.Get("tab.forecast", russian), 206f, 78f, 170f, 42f,
            () => player.OpenBook(1, 0), scale, tab == 1));
        panel.Append(new UiButton(Texts.Get("tab.log", russian), 388f, 78f, 170f, 42f,
            () => player.OpenBook(2, 0), scale, tab == 2));
        panel.Append(new UiButton(Texts.Get("btn.close", russian), 706f, 78f, 170f, 42f,
            IngameFancyUI.Close, scale));

        AddContent(panel);

        panel.Append(new UiButton(Texts.Get("btn.postcard", russian), 530f, 520f, 160f, 42f,
            player.OpenPostcard, scale));
        panel.Append(new UiButton(Texts.Get("btn.close", russian), 706f, 520f, 160f, 42f,
            IngameFancyUI.Close, scale));
    }

    private void AddContent(UIPanel panel)
    {
        if (tab == 0)
        {
            var lines = new List<string>(player.Current.Lines(russian))
            {
                "",
                Texts.Get("key.book", russian),
                Texts.Get("key.window", russian),
                Texts.Get("key.postcard", russian),
                "",
                Texts.Get("note.score", russian),
            };

            panel.Append(new PageText(lines, scale, new Color(236, 241, 248),
                26f, 30f, 0f, 136f, 848f, 366f, 0f, 0f));
            return;
        }

        if (tab == 1)
        {
            var lines = new List<string>(player.Current.ForecastRows(russian))
            {
                "",
                Texts.Get("forecast.header", russian),
                "",
                Texts.Get("forecast.note", russian),
            };

            panel.Append(new PageText(lines, scale, new Color(236, 241, 248),
                26f, 30f, 0f, 136f, 848f, 366f, 0f, 0f));
            return;
        }

        var logLines = new List<string>
        {
            player.Entries.Count + " " + Texts.Get("log.count", russian),
            "",
        };

        int remaining = player.Entries.Count - offset;
        if (remaining <= 0)
        {
            logLines.Add(Texts.Get("label.empty", russian));
        }
        else
        {
            for (int i = offset; i < player.Entries.Count && i < offset + 8; i++)
                logLines.Add("  " + player.Entries[i].Short(russian));
        }

        panel.Append(new PageText(logLines, scale, new Color(236, 241, 248),
            26f, 30f, 0f, 136f, 848f, 360f, 0f, 0f));

        panel.Append(new UiButton(Texts.Get("btn.older", russian), 24f, 520f, 160f, 42f,
            () => player.OpenBook(2, offset + 8), scale));
        panel.Append(new UiButton(Texts.Get("btn.newer", russian), 206f, 520f, 160f, 42f,
            () => player.OpenBook(2, offset - 8), scale));
    }
}


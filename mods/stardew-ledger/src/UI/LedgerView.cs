using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using GreenField.Ledger.Core;
using GreenField.Ledger.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewValley;

namespace GreenField.Ledger.UI
{
    /// <summary>Draws the finance dashboard over the game. No external texture assets required.</summary>
    public sealed class LedgerView
    {
        private const int BaseWidth = 640;
        private const int BaseHeight = 660;

        private readonly LedgerTracker _tracker;
        private readonly Func<ModConfig> _config;
        private readonly ITranslationHelper _i18n;

        public LedgerView(LedgerTracker tracker, Func<ModConfig> config, ITranslationHelper i18n)
        {
            this._tracker = tracker;
            this._config = config;
            this._i18n = i18n;
        }

        public void Draw(SpriteBatch batch, Texture2D pixel)
        {
            ModConfig config = this._config();
            float scale = Math.Max(0.7f, Math.Min(1.4f, config.Scale));
            int width = (int)(BaseWidth * scale);
            int height = (int)(BaseHeight * scale);
            int x = 36;
            int y = Math.Max(24, (Game1.viewport.Height - height) / 3);
            int innerW = width - S(40, scale);
            int innerX = x + S(20, scale);

            // frame and drop shadow
            Box(batch, pixel, x + 8, y + 8, width, height, Palette.Shadow);
            Box(batch, pixel, x, y, width, height, Palette.Background);
            Frame(batch, pixel, x, y, width, height, Palette.Border, 2);

            // header
            int headerH = S(52, scale);
            Box(batch, pixel, x + 2, y + 2, width - 4, headerH, Palette.Header);
            Box(batch, pixel, x + 2, y + headerH + 1, width - 4, 1, Palette.Divider);
            Text(batch, this.T("title"), innerX, y + S(7, scale), Palette.Title, 1.15f * scale, big: true);
            Text(batch, this.T("subtitle"), innerX + S(1, scale), y + S(35, scale), Palette.Muted, 0.72f * scale);

            IReadOnlyList<DayRecord> days = this._tracker.Days;
            DayRecord? today = days.Count > 0 ? days[days.Count - 1] : null;
            if (today is not null)
            {
                string date = Fmt(this.T("date.format"), SeasonNames.Get(today.Season), today.Day, today.Year);
                TextRight(batch, date, x + width - S(18, scale), y + S(18, scale), Palette.Muted, 0.9f * scale);
            }

            // KPI cards
            int window = Math.Max(2, config.DaysToShow);
            int gap = S(10, scale);
            int cardW = (width - S(40, scale) - gap * 3) / 4;
            int cardY = y + headerH + S(16, scale);
            int cardH = S(76, scale);

            long total = Analytics.SumNet(days, window);
            DayRecord? best = Analytics.BestDay(days, window);
            double average = Analytics.AverageNet(days, window);

            Card(batch, pixel, innerX, cardY, cardW, cardH,
                Fmt(this.T("kpi.period"), window), Gold(total), Palette.Net(total), scale);
            Card(batch, pixel, innerX + (cardW + gap), cardY, cardW, cardH,
                this.T("kpi.best"), best is null ? "—" : Gold(best.Net), best is null ? Palette.Muted : Palette.Positive, scale);
            Card(batch, pixel, innerX + (cardW + gap) * 2, cardY, cardW, cardH,
                this.T("kpi.average"), Gold((long)Math.Round(average)), Palette.Net((long)average), scale);
            Card(batch, pixel, innerX + (cardW + gap) * 3, cardY, cardW, cardH,
                this.T("kpi.wallet"), today is null ? "—" : Gold(Game1.player.Money), Palette.Accent, scale);

            // streak ribbon
            int streak = Analytics.ProfitableStreak(days);
            int ribbonY = cardY + cardH + S(10, scale);
            Box(batch, pixel, innerX, ribbonY, innerW, S(28, scale), Palette.Card);
            Text(batch, this.T("kpi.streak"), innerX + S(10, scale), ribbonY + S(7, scale), Palette.Muted, 0.85f * scale);
            TextRight(batch, streak + "  " + Gold(Analytics.MonthlyPace(days, window)) + " / 28d",
                innerX + innerW - S(10, scale), ribbonY + S(7, scale), streak > 0 ? Palette.Positive : Palette.Muted, 0.9f * scale);

            int cursor = ribbonY + S(28, scale) + S(10, scale);

            // goals
            if (config.ShowGoals)
            {
                Text(batch, this.T("goals.title"), innerX, cursor, Palette.Muted, 0.8f * scale);
                cursor += S(20, scale);

                if (config.DailyGoal <= 0 && config.SeasonGoal <= 0)
                {
                    Text(batch, this.T("goals.none"), innerX, cursor, Palette.Muted, 0.78f * scale);
                    cursor += S(26, scale);
                }
                else
                {
                    int barW = (innerW - gap) / 2;
                    int barY = cursor;
                    long seasonNet = today is null
                        ? 0L
                        : Analytics.SeasonNet(days, today.Year, today.Season);

                    if (config.DailyGoal > 0)
                    {
                        double dayProgress = Analytics.GoalProgress(today?.Net ?? 0L, config.DailyGoal);
                        GoalBar(batch, pixel, innerX, barY, barW, Fmt(this.T("goals.day"), Gold(config.DailyGoal)), Percent(dayProgress), dayProgress, Palette.Accent, scale);
                    }

                    if (config.SeasonGoal > 0)
                    {
                        double seasonProgress = Analytics.GoalProgress(seasonNet, config.SeasonGoal);
                        GoalBar(batch, pixel, innerX + barW + gap, barY, barW, Fmt(this.T("goals.season"), Gold(config.SeasonGoal)), Percent(seasonProgress), seasonProgress, Palette.Positive, scale);
                    }

                    cursor += S(30, scale);
                }

                cursor += S(8, scale);
            }

            // chart
            Text(batch, this.T("chart.title"), innerX, cursor, Palette.Muted, 0.8f * scale);
            cursor += S(20, scale);
            int chartX = innerX;
            int chartY = cursor;
            int chartW = innerW;
            int chartH = S(112, scale);

            IReadOnlyList<DayRecord> visible = Analytics.TakeLast(days, window);
            if (visible.Count == 0)
                Text(batch, this.T("chart.empty"), chartX + S(8, scale), chartY + S(40, scale), Palette.Muted, 0.9f * scale);
            else
                DrawChart(batch, pixel, visible, chartX, chartY, chartW, chartH, scale);

            cursor = chartY + chartH + S(14, scale);

            // heatmap
            if (config.ShowHeatmap)
            {
                Text(batch, this.T("heatmap.title"), innerX, cursor, Palette.Muted, 0.8f * scale);
                cursor += S(18, scale);
                DrawHeatmap(batch, pixel, days, innerX, cursor, innerW, scale);
                cursor += S(32, scale) + S(14, scale);
            }

            // categories (estimated shipping value by category)
            if (config.ShowCategories)
            {
                Box(batch, pixel, innerX, cursor, innerW, 1, Palette.Divider);
                Text(batch, this.T("categories.title"), innerX, cursor + S(8, scale), Palette.Muted, 0.8f * scale);

                IReadOnlyDictionary<string, long> values = Analytics.LatestShippedValue(days);
                KeyValuePair<string, long>[] items = values
                    .OrderByDescending(pair => pair.Value)
                    .Take(6)
                    .ToArray();

                int rowY = cursor + S(28, scale);
                if (items.Length == 0)
                {
                    Text(batch, this.T("categories.empty"), innerX, rowY, Palette.Muted, 0.85f * scale);
                }
                else
                {
                    KeyValuePair<string, long> top = items[0];
                    Text(batch, Fmt(this.T("categories.top"), this.T("category." + top.Key), Gold(top.Value)),
                        innerX, cursor + S(8, scale), Palette.Title, 0.78f * scale);

                    long max = Math.Max(1L, top.Value);
                    for (int i = 0; i < items.Length; i++)
                    {
                        int lineY = rowY + i * S(15, scale);
                        int barW = Math.Max(2, (int)((double)items[i].Value / max * S(300, scale)));
                        Text(batch, this.T("category." + items[i].Key), innerX, lineY, Palette.Text, 0.78f * scale);
                        Box(batch, pixel, innerX + S(130, scale), lineY + S(3, scale), barW, S(8, scale), Palette.Bar(i));
                        Text(batch, Gold(items[i].Value), innerX + S(130, scale) + barW + S(6, scale), lineY, Palette.Muted, 0.78f * scale);
                    }
                }
            }

            // footer
            int footerY = y + height - S(24, scale);
            Box(batch, pixel, x + 2, footerY - S(8, scale), width - 4, 1, Palette.Divider);
            Text(batch, Fmt(this.T("footer.hint"), config.ToggleKey), innerX, footerY - S(2, scale), Palette.Muted, 0.75f * scale);
        }

        private static void DrawChart(SpriteBatch batch, Texture2D pixel, IReadOnlyList<DayRecord> days, int x, int y, int w, int h, float scale)
        {
            long[] values = days.Select(day => day.Net).ToArray();
            long min = Math.Min(0L, values.Min());
            long max = Math.Max(0L, values.Max());
            long range = Math.Max(1L, max - min);

            for (int i = 0; i <= 4; i++)
                Box(batch, pixel, x, y + i * h / 4, w, 1, Palette.Grid);

            int zeroY = y + h - (int)((0L - min) * h / range);
            Box(batch, pixel, x, zeroY, w, 1, Palette.Divider);

            int previousX = 0;
            int previousY = 0;
            for (int i = 0; i < values.Length; i++)
            {
                int pointX = x + (int)((double)i / Math.Max(1, values.Length - 1) * (w - 3));
                int pointY = y + h - (int)((values[i] - min) * h / range);
                Color color = Palette.Net(values[i]);

                if (zeroY != pointY)
                {
                    int top = Math.Min(zeroY, pointY);
                    int barH = Math.Max(1, Math.Abs(zeroY - pointY));
                    Box(batch, pixel, pointX, top, 2, barH, Palette.ChartFill);
                }

                if (i > 0)
                    Line(batch, pixel, previousX, previousY, pointX, pointY, color);

                Box(batch, pixel, pointX - 2, pointY - 2, 5, 5, color);
                previousX = pointX;
                previousY = pointY;
            }

            long last = values[values.Length - 1];
            TextRight(batch, Gold(last), x + w - S(4, scale), y - S(18, scale), Palette.Net(last), 0.95f * scale);
        }

        private static void DrawHeatmap(SpriteBatch batch, Texture2D pixel, IReadOnlyList<DayRecord> days, int x, int y, int w, float scale)
        {
            const int columns = 14;
            int gap = S(4, scale);
            int cellW = (w - gap * (columns - 1)) / columns;
            int cellH = S(14, scale);
            IReadOnlyList<DayRecord> last = Analytics.TakeLast(days, columns * 2);

            for (int i = 0; i < columns * 2; i++)
            {
                int column = i % columns;
                int row = i / columns;
                int cellX = x + column * (cellW + gap);
                int cellY = y + row * (cellH + gap);

                Color color = Palette.Grid;
                if (i < last.Count)
                {
                    long net = last[i].Net;
                    color = net > 0 ? Palette.Positive : net < 0 ? Palette.Negative : Palette.Divider;
                }

                Box(batch, pixel, cellX, cellY, cellW, cellH, color);
                Box(batch, pixel, cellX, cellY, cellW, 1, Palette.Border * 0.45f);
            }
        }

        private static void GoalBar(SpriteBatch batch, Texture2D pixel, int x, int y, int w, string label, string value, double progress, Color color, float scale)
        {
            Text(batch, label, x, y, Palette.Muted, 0.75f * scale);
            TextRight(batch, value, x + w, y, color, 0.8f * scale);

            int barY = y + S(16, scale);
            Box(batch, pixel, x, barY, w, S(8, scale), Palette.Card);
            int fill = (int)(w * Math.Max(0d, Math.Min(1d, progress)));
            if (fill > 0)
                Box(batch, pixel, x, barY, fill, S(8, scale), color);
        }

        private static string Percent(double progress) => ((int)Math.Round(progress * 100d, MidpointRounding.AwayFromZero)).ToString(CultureInfo.InvariantCulture) + "%";

        private static void Card(SpriteBatch batch, Texture2D pixel, int x, int y, int w, int h, string label, string value, Color valueColor, float scale)
        {
            Box(batch, pixel, x, y, w, h, Palette.Card);
            Box(batch, pixel, x, y, w, 2, Palette.Border);
            Box(batch, pixel, x, y + h - 1, w, 1, Palette.Divider);
            Text(batch, label, x + S(9, scale), y + S(9, scale), Palette.Muted, 0.75f * scale);
            Text(batch, value, x + S(9, scale), y + S(36, scale), valueColor, 1.05f * scale);
        }

        private static void Line(SpriteBatch batch, Texture2D pixel, int x0, int y0, int x1, int y1, Color color)
        {
            int steps = Math.Max(Math.Abs(x1 - x0), Math.Abs(y1 - y0));
            if (steps == 0)
            {
                Box(batch, pixel, x0, y0, 2, 2, color);
                return;
            }

            for (int i = 0; i <= steps; i++)
            {
                int px = x0 + (x1 - x0) * i / steps;
                int py = y0 + (y1 - y0) * i / steps;
                Box(batch, pixel, px, py, 2, 2, color);
            }
        }

        private static void Frame(SpriteBatch batch, Texture2D pixel, int x, int y, int w, int h, Color color, int thickness)
        {
            Box(batch, pixel, x, y, w, thickness, color);
            Box(batch, pixel, x, y + h - thickness, w, thickness, color);
            Box(batch, pixel, x, y, thickness, h, color);
            Box(batch, pixel, x + w - thickness, y, thickness, h, color);
        }

        private static void Box(SpriteBatch batch, Texture2D pixel, int x, int y, int w, int h, Color color)
        {
            if (w <= 0 || h <= 0)
                return;
            batch.Draw(pixel, new Rectangle(x, y, w, h), color);
        }

        private static void Text(SpriteBatch batch, string value, int x, int y, Color color, float scale = 1f, bool big = false)
        {
            SpriteFont font = big ? Game1.dialogueFont : Game1.smallFont;
            batch.DrawString(font, value, new Vector2(x, y), color, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
        }

        private static void TextRight(SpriteBatch batch, string value, int right, int y, Color color, float scale = 1f, bool big = false)
        {
            SpriteFont font = big ? Game1.dialogueFont : Game1.smallFont;
            float width = font.MeasureString(value).X * scale;
            Text(batch, value, (int)(right - width), y, color, scale, big);
        }

        private static int S(int value, float scale) => (int)Math.Round(value * scale, MidpointRounding.AwayFromZero);

        private static string Gold(long value) => value.ToString("N0", CultureInfo.InvariantCulture) + "g";

        private static string Fmt(string template, params object[] args) => string.Format(CultureInfo.InvariantCulture, template, args);

        private string T(string key) => this._i18n.Get(key).ToString();
    }
}

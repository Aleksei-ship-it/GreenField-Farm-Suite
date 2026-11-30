using System;
using System.Collections.Generic;
using System.Globalization;
using GreenField.Diary.Core;
using GreenField.Diary.Models;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewValley;

namespace GreenField.Diary.UI
{
    /// <summary>Draws the diary and the postcard over the game using only a 1x1 pixel.</summary>
    public sealed class DiaryView
    {
        private const int BaseWidth = 660;
        private const int BaseHeight = 560;
        private const int CardWidth = 560;
        private const int CardHeight = 420;

        private readonly Func<ModConfig> _config;
        private readonly ITranslationHelper _i18n;

        public DiaryView(Func<ModConfig> config, ITranslationHelper i18n)
        {
            this._config = config;
            this._i18n = i18n;
        }

        public void Draw(SpriteBatch batch, Texture2D pixel, DiaryDay? day, int index, int count, bool postcard)
        {
            ModConfig config = this._config();
            float scale = Math.Max(0.7f, Math.Min(1.4f, config.Scale));

            if (day is null)
            {
                this.DrawEmpty(batch, pixel, scale);
                return;
            }

            if (postcard)
                this.DrawPostcard(batch, pixel, day, scale);
            else
                this.DrawBook(batch, pixel, day, index, count, config, scale);
        }

        /*********
        ** Private methods
        *********/

        private void DrawBook(SpriteBatch batch, Texture2D pixel, DiaryDay day, int index, int count, ModConfig config, float scale)
        {
            int width = S(BaseWidth, scale);
            int height = S(BaseHeight, scale);
            int x = 36;
            int y = Math.Max(20, (Game1.viewport.Height - height) / 3);
            int innerX = x + S(22, scale);
            int innerW = width - S(44, scale);

            Box(batch, pixel, x + 8, y + 8, width, height, Palette.Shadow);
            Box(batch, pixel, x, y, width, height, Palette.Background);
            Frame(batch, pixel, x, y, width, height, Palette.Border, 2);

            int headerH = S(54, scale);
            Box(batch, pixel, x + 2, y + 2, width - 4, headerH, Palette.Header);
            Box(batch, pixel, x + 2, y + headerH + 1, width - 4, 1, Palette.Divider);
            Text(batch, this.T("title"), innerX, y + S(8, scale), Palette.Title, 1.15f * scale, big: true);
            Text(batch, this.T("subtitle"), innerX + S(2, scale), y + S(36, scale), Palette.Muted, 0.72f * scale);
            TextRight(batch, day.Label, x + width - S(18, scale), y + S(18, scale), Palette.Accent, 0.9f * scale);

            DiaryMood mood = DiaryComposer.Mood(day);
            int ribbonY = y + headerH + S(12, scale);
            Box(batch, pixel, innerX, ribbonY, innerW, S(28, scale), Palette.Card);
            Box(batch, pixel, innerX, ribbonY, S(4, scale), S(28, scale), Palette.Mood(mood));
            Text(batch, this.T(DiaryComposer.MoodKey(mood)), innerX + S(12, scale), ribbonY + S(7, scale), Palette.Mood(mood), 0.9f * scale);
            TextRight(batch, Fmt(this.T("entry.position"), index + 1, count), x + width - S(18, scale), ribbonY + S(7, scale), Palette.Muted, 0.8f * scale);

            int proseY = ribbonY + S(28, scale) + S(14, scale);
            int statsH = S(52, scale);
            int footerH = S(26, scale);
            int proseH = height - (proseY - y) - statsH - footerH - S(8, scale);
            this.DrawProse(batch, day, innerX, proseY, innerW, proseH, scale);

            int statsY = y + height - footerH - statsH - S(2, scale);
            Box(batch, pixel, innerX, statsY, innerW, 1, Palette.Divider);
            int columnW = innerW / 3;
            DrawStat(batch, pixel, innerX, statsY + S(10, scale), columnW, this.T("stat.net"), Gold(day.Net), Palette.Net(day.Net), scale);

            string shipping = config.ShowShipments && day.ShippedValue > 0 ? Gold(day.ShippedValue) : "—";
            DrawStat(batch, pixel, innerX + columnW, statsY + S(10, scale), columnW, this.T("stat.shipped"), shipping, Palette.Accent, scale);

            string energy = config.ShowEnergy && day.EnergyMax > 0
                ? day.EnergyEnd + " / " + day.EnergyMax
                : "—";
            DrawStat(batch, pixel, innerX + columnW * 2, statsY + S(10, scale), columnW, this.T("stat.energy"), energy, Palette.Text, scale);

            int footerY = y + height - footerH + S(4, scale);
            Box(batch, pixel, x + 2, footerY - S(8, scale), width - 4, 1, Palette.Divider);
            Text(batch, Fmt(this.T("footer.hint"), config.ToggleKey, config.PostcardKey), innerX, footerY - S(2, scale), Palette.Muted, 0.72f * scale);
        }

        private void DrawPostcard(SpriteBatch batch, Texture2D pixel, DiaryDay day, float scale)
        {
            int width = S(CardWidth, scale);
            int height = S(CardHeight, scale);
            int x = Math.Max(20, (Game1.viewport.Width - width) / 2);
            int y = Math.Max(20, (Game1.viewport.Height - height) / 3);
            int innerX = x + S(28, scale);
            int innerW = width - S(56, scale);

            Box(batch, pixel, x + 10, y + 10, width, height, Palette.Shadow);
            Box(batch, pixel, x, y, width, height, Palette.Background);
            Frame(batch, pixel, x, y, width, height, Palette.Border, 3);
            Frame(batch, pixel, x + S(10, scale), y + S(10, scale), width - S(20, scale), height - S(20, scale), Palette.Divider, 1);

            DiaryMood mood = DiaryComposer.Mood(day);
            Text(batch, this.T("label.postcard"), innerX, y + S(26, scale), Palette.Accent, 0.8f * scale);
            Text(batch, day.Label, innerX, y + S(58, scale), Palette.Title, 1.1f * scale, big: true);
            Box(batch, pixel, innerX, y + S(102, scale), S(60, scale), 2, Palette.Mood(mood));

            this.DrawProse(batch, day, innerX, y + S(124, scale), innerW, height - S(190, scale), scale);

            TextRight(batch, this.T("signoff"), x + width - S(30, scale), y + height - S(60, scale), Palette.Muted, 0.78f * scale);
            Text(batch, Fmt(this.T("footer.card"), this._config().PostcardKey), innerX, y + height - S(34, scale), Palette.Muted, 0.75f * scale);
        }

        private void DrawEmpty(SpriteBatch batch, Texture2D pixel, float scale)
        {
            int width = S(520, scale);
            int height = S(180, scale);
            int x = Math.Max(20, (Game1.viewport.Width - width) / 2);
            int y = Math.Max(20, (Game1.viewport.Height - height) / 3);

            Box(batch, pixel, x + 8, y + 8, width, height, Palette.Shadow);
            Box(batch, pixel, x, y, width, height, Palette.Background);
            Frame(batch, pixel, x, y, width, height, Palette.Border, 2);
            Text(batch, this.T("title"), x + S(24, scale), y + S(28, scale), Palette.Title, 1.1f * scale, big: true);
            Text(batch, this.T("empty"), x + S(24, scale), y + S(88, scale), Palette.Text, 0.9f * scale);
            Text(batch, this.T("empty.hint"), x + S(24, scale), y + S(122, scale), Palette.Muted, 0.78f * scale);
        }

        private void DrawProse(SpriteBatch batch, DiaryDay day, int x, int y, int width, int height, float scale)
        {
            ModConfig config = this._config();
            IReadOnlyList<DiarySentence> sentences = DiaryComposer.Compose(
                day,
                key => this.T("category." + key),
                showShipping: config.ShowShipments,
                showEnergy: config.ShowEnergy);
            var lines = new List<string>();
            foreach (DiarySentence sentence in sentences)
            {
                string text = Fmt(this.T(sentence.Key), sentence.Args);
                lines.AddRange(Wrap(text, Game1.smallFont, width / scale));
                lines.Add(string.Empty);
            }

            int lineHeight = S(23, scale);
            int maxLines = Math.Max(1, height / Math.Max(1, lineHeight));
            for (int i = 0; i < Math.Min(lines.Count, maxLines); i++)
            {
                if (lines[i].Length == 0)
                    continue;
                Text(batch, lines[i], x, y + i * lineHeight, Palette.Text, 0.94f * scale);
            }
        }

        private static void DrawStat(SpriteBatch batch, Texture2D pixel, int x, int y, int width, string label, string value, Color color, float scale)
        {
            Text(batch, label, x, y, Palette.Muted, 0.75f * scale);
            Text(batch, value, x, y + S(18, scale), color, 0.95f * scale);
            if (width > S(4, scale))
                Box(batch, pixel, x + width - S(12, scale), y, 1, S(34, scale), Palette.Divider);
        }

        private static List<string> Wrap(string text, SpriteFont font, float maxWidth)
        {
            var result = new List<string>();
            if (string.IsNullOrEmpty(text))
                return result;

            string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string current = string.Empty;
            foreach (string word in words)
            {
                string candidate = current.Length == 0 ? word : current + " " + word;
                if (current.Length > 0 && font.MeasureString(candidate).X > maxWidth)
                {
                    result.Add(current);
                    current = word;
                }
                else
                {
                    current = candidate;
                }
            }

            if (current.Length > 0)
                result.Add(current);
            return result;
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

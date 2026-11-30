using System;
using System.Globalization;
using GreenField.Diary.Core;
using GreenField.Diary.Models;
using GreenField.Diary.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace GreenField.Diary
{
    /// <summary>
    /// Read-only in-game diary. It saves snapshots in SMAPI save data, draws an overlay,
    /// and never changes game state, economy, inventory, or input beyond its UI toggle.
    /// </summary>
    internal sealed class ModEntry : Mod
    {
        private ModConfig _config = new ModConfig();
        private DiaryTracker _tracker = null!;
        private DiaryView _view = null!;
        private Texture2D? _pixel;
        private bool _visible;
        private bool _postcard;
        private int _selected;

        public override void Entry(IModHelper helper)
        {
            this._config = helper.ReadConfig<ModConfig>() ?? new ModConfig();
            this._tracker = new DiaryTracker(helper, this.Monitor, () => this._config);
            this._view = new DiaryView(() => this._config, helper.Translation);

            helper.Events.GameLoop.SaveLoaded += this.OnSaveLoaded;
            helper.Events.GameLoop.DayStarted += this.OnDayStarted;
            helper.Events.GameLoop.DayEnding += this.OnDayEnding;
            helper.Events.Input.ButtonPressed += this.OnButtonPressed;
            helper.Events.Display.Rendered += this.OnRendered;

            helper.ConsoleCommands.Add("diary.report", "Print recent diary entries. Usage: diary.report [days]", this.OnReportCommand);
            helper.ConsoleCommands.Add("diary.postcard", "Print a shareable text postcard. Usage: diary.postcard [days-ago]", this.OnPostcardCommand);

            this.Monitor.Log("Loaded. Press K to open the diary, P for a postcard.", LogLevel.Info);
        }

        /*********
        ** Private methods
        *********/

        private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
        {
            this._tracker.Load();
            this._selected = 0;
            this._visible = false;
            this._postcard = false;
            this.Monitor.Log("Diary history loaded.", LogLevel.Trace);
        }

        private void OnDayStarted(object? sender, DayStartedEventArgs e)
        {
            this._tracker.OnDayStarted(sender, e);
        }

        private void OnDayEnding(object? sender, DayEndingEventArgs e)
        {
            this._tracker.OnDayEnding(sender, e);
        }

        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (!Context.IsWorldReady)
                return;

            if (e.Button == SButton.Escape && this._visible)
            {
                if (this._postcard)
                    this._postcard = false;
                else
                    this._visible = false;
                return;
            }

            if (e.Button == this.ParseKey(this._config.ToggleKey, SButton.K))
            {
                this._visible = !this._visible;
                this._postcard = false;
                this.Monitor.Log("Diary UI " + (this._visible ? "opened" : "closed") + ".", LogLevel.Trace);
                return;
            }

            if (!this._visible)
                return;

            if (e.Button == this.ParseKey(this._config.PostcardKey, SButton.P))
            {
                this._postcard = !this._postcard;
                this.Monitor.Log("Postcard view " + (this._postcard ? "enabled" : "disabled") + ".", LogLevel.Trace);
                return;
            }

            if (this._postcard)
                return;

            if (e.Button == SButton.Left)
                this._selected = Math.Max(0, this._selected - 1);
            else if (e.Button == SButton.Right)
                this._selected = Math.Min(Math.Max(0, this._tracker.Days.Count - 1), this._selected + 1);
            else if (e.Button == SButton.Home)
                this._selected = Math.Max(0, this._tracker.Days.Count - 1);
        }

        private void OnRendered(object? sender, RenderedEventArgs e)
        {
            if (!Context.IsWorldReady || !this._visible)
                return;

            this._pixel ??= new Texture2D(Game1.graphics.GraphicsDevice, 1, 1);
            this._pixel.SetData(new[] { Color.White });

            int count = this._tracker.Days.Count;
            if (count == 0)
            {
                this._view.Draw(e.SpriteBatch, this._pixel, null, 0, 0, false);
                return;
            }

            this._selected = Math.Max(0, Math.Min(count - 1, this._selected));
            int index = Math.Max(0, Math.Min(count - 1, count - 1 - this._selected));
            DiaryDay day = this._tracker.Days[index];
            this._view.Draw(e.SpriteBatch, this._pixel, day, index, count, this._postcard);
        }

        private SButton ParseKey(string? value, SButton fallback)
        {
            return Enum.TryParse(value ?? string.Empty, ignoreCase: true, out SButton button) ? button : fallback;
        }

        private void OnReportCommand(string command, string[] args)
        {
            if (!Context.IsWorldReady)
            {
                this.Monitor.Log("Load a save first.", LogLevel.Warn);
                return;
            }

            int days = this._config.DaysToShow;
            if (args.Length > 0 && int.TryParse(args[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
                days = Math.Max(1, Math.Min(365, parsed));

            var lines = new System.Collections.Generic.List<string>();
            for (int i = Math.Max(0, this._tracker.Days.Count - days); i < this._tracker.Days.Count; i++)
            {
                DiaryDay day = this._tracker.Days[i];
                DiaryMood mood = DiaryComposer.Mood(day);
                lines.Add($"{day.Label} | {this.Helper.Translation.Get(DiaryComposer.MoodKey(mood))} | net {day.Net} | {this.T("stat.shipped")} {day.ShippedValue}");
            }

            if (lines.Count == 0)
                this.Monitor.Log("No diary entries yet.", LogLevel.Info);
            else
                this.Monitor.Log("Diary — last " + lines.Count + " entries:\n" + string.Join("\n", lines), LogLevel.Info);
        }

        private void OnPostcardCommand(string command, string[] args)
        {
            if (!Context.IsWorldReady)
            {
                this.Monitor.Log("Load a save first.", LogLevel.Warn);
                return;
            }

            if (this._tracker.Days.Count == 0)
            {
                this.Monitor.Log("No diary entries yet.", LogLevel.Info);
                return;
            }

            int offset = 0;
            if (args.Length > 0 && int.TryParse(args[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int parsed))
                offset = Math.Max(0, Math.Min(this._tracker.Days.Count - 1, parsed));

            int index = Math.Max(0, this._tracker.Days.Count - 1 - offset);
            DiaryDay day = this._tracker.Days[index];
            var parts = new System.Collections.Generic.List<string>();
            parts.Add(this.T("label.postcard") + " — " + day.Label);
            foreach (DiarySentence sentence in DiaryComposer.Compose(
                day,
                key => this.T("category." + key),
                showShipping: this._config.ShowShipments,
                showEnergy: this._config.ShowEnergy))
                parts.Add(this.T(sentence.Key, sentence.Args));
            parts.Add(this.T("signoff"));
            this.Monitor.Log(string.Join("\n", parts), LogLevel.Info);
        }

        private string T(string key, params object[] args) => args.Length == 0
            ? this.Helper.Translation.Get(key).ToString()
            : string.Format(CultureInfo.InvariantCulture, this.Helper.Translation.Get(key).ToString(), args);
    }
}

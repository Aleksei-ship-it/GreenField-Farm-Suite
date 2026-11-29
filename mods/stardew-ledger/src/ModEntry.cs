using System;
using System.Globalization;
using GreenField.Ledger.Core;
using GreenField.Ledger.Models;
using GreenField.Ledger.UI;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace GreenField.Ledger
{
    /// <summary>The mod entry point. Ledger is a read-only finance overlay: it never changes game state.</summary>
    internal sealed class ModEntry : Mod
    {
        private ModConfig _config = new ModConfig();
        private LedgerTracker _tracker = null!;
        private LedgerView _view = null!;
        private Texture2D? _pixel;
        private SButton _toggle;
        private bool _visible;

        public override void Entry(IModHelper helper)
        {
            this._config = helper.ReadConfig<ModConfig>() ?? new ModConfig();
            this._toggle = ParseKey(this._config.ToggleKey, SButton.L);

            this._tracker = new LedgerTracker(helper, this.Monitor, () => this._config);
            this._view = new LedgerView(this._tracker, () => this._config, helper.Translation);
            this._tracker.DayClosed += this.OnDayClosed;

            helper.Events.GameLoop.SaveLoaded += this.OnSaveLoaded;
            helper.Events.GameLoop.DayStarted += this._tracker.OnDayStarted;
            helper.Events.GameLoop.DayEnding += this._tracker.OnDayEnding;
            helper.Events.Input.ButtonPressed += this.OnButtonPressed;
            helper.Events.Display.Rendered += this.OnRendered;

            helper.ConsoleCommands.Add("ledger.report", "Print the farm finance summary. Usage: ledger.report [days]", this.OnReportCommand);

            this.Monitor.Log($"Loaded. Press {this._toggle} in-game to open the dashboard.", LogLevel.Info);
        }

        /*********
        ** Private methods
        *********/

        private void OnSaveLoaded(object? sender, SaveLoadedEventArgs e)
        {
            this._visible = false;
            this._tracker.Reset();
            this._tracker.Load();
        }

        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {
            if (!Context.IsWorldReady)
                return;

            if (e.Button == SButton.Escape && this._visible)
            {
                this._visible = false;
                return;
            }

            if (e.Button == this._toggle)
                this._visible = !this._visible;
        }

        private void OnRendered(object? sender, RenderedEventArgs e)
        {
            if (!Context.IsWorldReady || !this._visible)
                return;

            if (this._pixel is null)
            {
                this._pixel = new Texture2D(Game1.graphics.GraphicsDevice, 1, 1);
                this._pixel.SetData(new[] { Color.White });
            }

            this._view.Draw(e.SpriteBatch, this._pixel);
        }

        private void OnDayClosed(DayRecord day)
        {
            if (!this._config.ShowSummaryOnDayStart || day.Net == 0)
                return;

            string message = string.Format(CultureInfo.InvariantCulture, this.T("daystart.message"), day.Label, day.Net);
            this.Monitor.Log(message, LogLevel.Info);
        }

        private void OnReportCommand(string command, string[] args)
        {
            int days = this._config.DaysToShow;
            if (args.Length > 0 && (!int.TryParse(args[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out days) || days < 1))
            {
                this.Monitor.Log("Usage: ledger.report [positive number of days]", LogLevel.Warn);
                return;
            }

            if (this._tracker.Days.Count == 0)
            {
                this.Monitor.Log(this.T("report.empty"), LogLevel.Info);
                return;
            }

            double average = Analytics.AverageNet(this._tracker.Days, days);
            DayRecord? best = Analytics.BestDay(this._tracker.Days, days);
            long total = Analytics.SumNet(this._tracker.Days, days);
            int streak = Analytics.ProfitableStreak(this._tracker.Days);

            this.Monitor.Log(string.Format(CultureInfo.InvariantCulture, this.T("report.header"), days), LogLevel.Info);
            this.Monitor.Log(string.Format(CultureInfo.InvariantCulture, this.T("report.total"), total), LogLevel.Info);
            this.Monitor.Log(string.Format(CultureInfo.InvariantCulture, this.T("report.average"), (long)Math.Round(average)), LogLevel.Info);
            if (best is not null)
                this.Monitor.Log(string.Format(CultureInfo.InvariantCulture, this.T("report.best"), best.Label, best.Net), LogLevel.Info);
            this.Monitor.Log(string.Format(CultureInfo.InvariantCulture, this.T("report.streak"), streak), LogLevel.Info);
            this.Monitor.Log(string.Format(CultureInfo.InvariantCulture, this.T("report.shipping"), days, Analytics.TotalShippedValue(this._tracker.Days, days)), LogLevel.Info);

            DayRecord? lastDay = this._tracker.Days.Count > 0 ? this._tracker.Days[this._tracker.Days.Count - 1] : null;
            if (lastDay is not null)
                this.Monitor.Log(string.Format(CultureInfo.InvariantCulture, this.T("report.season"), Analytics.SeasonNet(this._tracker.Days, lastDay.Year, lastDay.Season)), LogLevel.Info);
        }

        private static SButton ParseKey(string? raw, SButton fallback)
        {
            return !string.IsNullOrWhiteSpace(raw) && Enum.TryParse(raw, ignoreCase: true, out SButton button)
                ? button
                : fallback;
        }

        private string T(string key) => this.Helper.Translation.Get(key).ToString();
    }
}

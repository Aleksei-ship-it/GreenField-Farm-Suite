using System;
using System.Collections.Generic;
using System.Globalization;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace GreenField.FarmAssistant
{
    /// <summary>
    /// Read-only quality-of-life assistant. It never changes game state: it only logs
    /// a morning briefing, a gentle low-energy warning, and responds to farm.status.
    /// </summary>
    internal sealed class ModEntry : Mod
    {
        private ModConfig _config = new ModConfig();
        private bool _warnedToday;

        public override void Entry(IModHelper helper)
        {
            this._config = helper.ReadConfig<ModConfig>() ?? new ModConfig();

            helper.Events.GameLoop.DayStarted += this.OnDayStarted;
            helper.Events.GameLoop.TimeChanged += this.OnTimeChanged;
            helper.ConsoleCommands.Add("farm.status", "Print the current farm briefing. Usage: farm.status", this.OnStatusCommand);

            this.Monitor.Log($"Loaded. Type farm.status in the SMAPI console for a farm briefing.", LogLevel.Info);
        }

        private void OnDayStarted(object? sender, DayStartedEventArgs e)
        {
            this._warnedToday = false;

            if (!Context.IsWorldReady || !this._config.ShowMorningBriefing)
                return;

            this.Monitor.Log(this.BuildBriefing(), LogLevel.Info);
        }

        private void OnTimeChanged(object? sender, TimeChangedEventArgs e)
        {
            if (!Context.IsWorldReady || !this._config.LowEnergyWarning || this._warnedToday)
                return;
            if (e.NewTime < this._config.WarningTime)
                return;

            int max = Game1.player.MaxStamina;
            if (max <= 0)
                return;

            double ratio = Math.Max(0f, Game1.player.Stamina) / max;
            if (ratio > this._config.LowEnergyThreshold)
                return;

            this._warnedToday = true;
            this.Monitor.Log(this.T("energy.warning"), LogLevel.Warn);
        }

        private void OnStatusCommand(string command, string[] args)
        {
            if (!Context.IsWorldReady)
            {
                this.Monitor.Log(this.T("command.noSave"), LogLevel.Warn);
                return;
            }

            this.Monitor.Log(this.BuildBriefing(), LogLevel.Info);
        }

        private string BuildBriefing()
        {
            var lines = new List<string>
            {
                string.Format(CultureInfo.InvariantCulture, this.T("briefing.date"), this.SeasonName(), Game1.dayOfMonth, Game1.year),
                string.Format(CultureInfo.InvariantCulture, this.T("briefing.weather"), this.WeatherName()),
                string.Format(CultureInfo.InvariantCulture, this.T("briefing.wallet"), Game1.player.Money),
                string.Format(CultureInfo.InvariantCulture, this.T("briefing.energy"), (int)Math.Max(0f, Game1.player.Stamina), Game1.player.MaxStamina)
            };

            if (this._config.WateringReminder && !this.IsWetWeather() && !this.IsWinter())
                lines.Add(this.T("briefing.water"));

            int binCount = this.ShippingBinCount();
            if (binCount > 0)
                lines.Add(string.Format(CultureInfo.InvariantCulture, this.T("briefing.shipping"), binCount));

            return string.Join("  |  ", lines);
        }

        private int ShippingBinCount()
        {
            try
            {
                return Game1.getFarm().getShippingBin(Game1.player).Count;
            }
            catch (Exception)
            {
                return 0;
            }
        }

        private bool IsWinter() => string.Equals(Game1.currentSeason, "winter", StringComparison.OrdinalIgnoreCase);

        private bool IsWetWeather()
        {
            string weather = Game1.weatherForTomorrow ?? string.Empty;
            return weather.IndexOf("rain", StringComparison.OrdinalIgnoreCase) >= 0
                || weather.IndexOf("storm", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private string WeatherName()
        {
            string weather = Game1.weatherForTomorrow ?? string.Empty;
            string key;
            if (weather.IndexOf("rain", StringComparison.OrdinalIgnoreCase) >= 0)
                key = "weather.rain";
            else if (weather.IndexOf("storm", StringComparison.OrdinalIgnoreCase) >= 0)
                key = "weather.storm";
            else if (weather.IndexOf("snow", StringComparison.OrdinalIgnoreCase) >= 0)
                key = "weather.snow";
            else if (weather.IndexOf("wedding", StringComparison.OrdinalIgnoreCase) >= 0)
                key = "weather.wedding";
            else if (weather.IndexOf("sun", StringComparison.OrdinalIgnoreCase) >= 0)
                key = "weather.sun";
            else
                key = "weather.unknown";

            return this.T(key);
        }

        private string SeasonName()
        {
            string season = Game1.currentSeason ?? string.Empty;
            int index = season.ToLowerInvariant() switch
            {
                "spring" => 0,
                "summer" => 1,
                "fall" => 2,
                "autumn" => 2,
                "winter" => 3,
                _ => 0
            };

            return this.T("season." + index.ToString(CultureInfo.InvariantCulture));
        }

        private string T(string key) => this.Helper.Translation.Get(key).ToString();
    }
}

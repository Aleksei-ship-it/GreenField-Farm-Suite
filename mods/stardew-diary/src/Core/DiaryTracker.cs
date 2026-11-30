using System;
using System.Collections.Generic;
using GreenField.Diary.Models;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace GreenField.Diary.Core
{
    /// <summary>
    /// Captures a read-only snapshot for every in-game day. The previous day is finalised
    /// at the next DayStarted, when the wallet already includes yesterday's shipments.
    /// The shipping bin and energy are sampled at DayEnding, before they are cleared.
    /// </summary>
    public sealed class DiaryTracker
    {
        public const string SaveKey = "greenfield.diary.history";

        private readonly IModHelper _helper;
        private readonly IMonitor _monitor;
        private readonly Func<ModConfig> _config;
        private DiarySaveData _data = new DiarySaveData();
        private DiaryDay? _open;
        private long _earnedStatStart;

        public DiaryTracker(IModHelper helper, IMonitor monitor, Func<ModConfig> config)
        {
            this._helper = helper;
            this._monitor = monitor;
            this._config = config;
        }

        public IReadOnlyList<DiaryDay> Days => this._data.Days;

        /// <summary>Save data belongs to the host on a loaded save.</summary>
        private bool CanPersist => Context.IsWorldReady && Context.IsMainPlayer;

        public void Reset()
        {
            this._open = null;
            this._earnedStatStart = 0L;
            this._data = new DiarySaveData();
        }

        public void Load()
        {
            if (!this.CanPersist)
            {
                this.Reset();
                return;
            }

            try
            {
                this._data = this._helper.Data.ReadSaveData<DiarySaveData>(SaveKey) ?? new DiarySaveData();
                this._data.Days ??= new List<DiaryDay>();
                foreach (DiaryDay day in this._data.Days)
                {
                    if (string.IsNullOrWhiteSpace(day.Weather))
                        day.Weather = "sun";
                    if (string.IsNullOrWhiteSpace(day.TopCategory))
                        day.TopCategory = "other";
                }

                this._monitor.Log($"Loaded {this._data.Days.Count} diary entr(y|ies).", LogLevel.Trace);
            }
            catch (Exception ex)
            {
                this._monitor.Log($"Could not read diary history; starting fresh. {ex.Message}", LogLevel.Warn);
                this._data = new DiarySaveData();
            }
        }

        public void OnDayStarted(object? sender, DayStartedEventArgs e)
        {
            if (!Context.IsWorldReady)
                return;

            this.CloseOpenDay();

            this._open = new DiaryDay
            {
                Year = Game1.year,
                Season = SeasonNames.FromGameValue(Game1.currentSeason),
                Day = Game1.dayOfMonth,
                Weather = DiaryComposer.Normalize(Game1.weatherForTomorrow)
            };
            this._earnedStatStart = (long)Game1.player.totalMoneyEarned;
            this._open.WalletStart = Game1.player.Money;

            this._data.Days.Add(this._open);
            this.Trim();
            this.Save();
            this._monitor.Log($"Diary day started: {this._open.Label} (entries: {this._data.Days.Count}).", LogLevel.Trace);
        }

        public void OnDayEnding(object? sender, DayEndingEventArgs e)
        {
            if (this._open is null || !Context.IsWorldReady)
                return;

            try
            {
                var values = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
                foreach (Item item in Game1.getFarm().getShippingBin(Game1.player))
                {
                    if (item is null)
                        continue;

                    string category = CategoryMapper.Map(item.Category);
                    long value = item.sellToStorePrice() * (long)item.Stack;
                    values[category] = values.TryGetValue(category, out long oldValue) ? oldValue + value : value;
                    this._open.ShippedCount += item.Stack;
                }

                this._open.ShippedValue = 0L;
                foreach (KeyValuePair<string, long> pair in values)
                {
                    this._open.ShippedValue += pair.Value;
                    if (pair.Value > this._openTopValue)
                    {
                        this._openTopValue = pair.Value;
                        this._open.TopCategory = pair.Key;
                    }
                }
            }
            catch (Exception ex)
            {
                this._monitor.Log($"Could not sample the shipping bin: {ex.Message}", LogLevel.Warn);
            }

            this._open.EnergyEnd = (int)Math.Max(0f, Game1.player.Stamina);
            this._open.EnergyMax = Game1.player.MaxStamina;
            this.Save();
        }

        private long _openTopValue;

        public void Save()
        {
            if (!this.CanPersist)
                return;

            try
            {
                this._helper.Data.WriteSaveData(SaveKey, this._data);
            }
            catch (Exception ex)
            {
                this._monitor.Log($"Could not save diary history: {ex.Message}", LogLevel.Warn);
            }
        }

        private void CloseOpenDay()
        {
            if (this._open is null)
                return;

            DiaryDay day = this._open;
            day.WalletEnd = Game1.player.Money;
            day.Net = day.WalletEnd - day.WalletStart;
            day.Earned = Math.Max(0L, (long)Game1.player.totalMoneyEarned - this._earnedStatStart);
            this._open = null;
            this._openTopValue = 0L;
        }

        private void Trim()
        {
            int keep = Math.Max(7, this._config().KeepDays);
            while (this._data.Days.Count > keep)
                this._data.Days.RemoveAt(0);
        }
    }
}

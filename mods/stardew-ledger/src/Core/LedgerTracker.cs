using System;
using System.Collections.Generic;
using GreenField.Ledger.Models;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;

namespace GreenField.Ledger.Core
{
    /// <summary>
    /// Captures a financial snapshot for every in-game day.
    ///
    /// Timing matters: the shipping bin is paid out during the sleep transition, so the
    /// previous day is finalised at the NEXT DayStarted, when the wallet already includes
    /// yesterday's shipments. The bin itself is sampled at DayEnding, before it is cleared.
    /// </summary>
    public sealed class LedgerTracker
    {
        public const string SaveKey = "greenfield.ledger.history";

        private readonly IModHelper _helper;
        private readonly IMonitor _monitor;
        private readonly Func<ModConfig> _config;
        private LedgerSaveData _data = new LedgerSaveData();
        private DayRecord? _open;

        public LedgerTracker(IModHelper helper, IMonitor monitor, Func<ModConfig> config)
        {
            this._helper = helper;
            this._monitor = monitor;
            this._config = config;
        }

        public IReadOnlyList<DayRecord> Days => this._data.Days;

        public DayRecord? Current => this._open;

        /// <summary>Raised after a day has been finalised.</summary>
        public event Action<DayRecord>? DayClosed;

        /// <summary>Save data is only available to the host on a loaded save.</summary>
        private bool CanPersist => Context.IsWorldReady && Context.IsMainPlayer;

        /// <summary>Discards in-memory state when switching saves.</summary>
        public void Reset()
        {
            this._open = null;
            this._data = new LedgerSaveData();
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
                this._data = this._helper.Data.ReadSaveData<LedgerSaveData>(SaveKey) ?? new LedgerSaveData();
                this._data.Days ??= new List<DayRecord>();
                foreach (DayRecord day in this._data.Days)
                {
                    day.Shipped ??= new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                    day.ShippedValue ??= new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);
                }

                this._monitor.Log($"Loaded {this._data.Days.Count} day(s) of history.", LogLevel.Trace);
            }
            catch (Exception ex)
            {
                this._monitor.Log($"Could not read ledger history; starting fresh. {ex.Message}", LogLevel.Warn);
                this._data = new LedgerSaveData();
            }
        }

        public void OnDayStarted(object? sender, DayStartedEventArgs e)
        {
            if (!Context.IsWorldReady)
                return;

            this.CloseOpenDay();

            this._open = new DayRecord
            {
                Year = Game1.year,
                Season = SeasonNames.FromGameValue(Game1.currentSeason),
                Day = Game1.dayOfMonth,
                WalletStart = Game1.player.Money,
                EarnedStatStart = (long)Game1.player.totalMoneyEarned
            };

            this._data.Days.Add(this._open);
            this.Trim();
            this.Save();
        }

        public void OnDayEnding(object? sender, DayEndingEventArgs e)
        {
            if (this._open is null || !Context.IsWorldReady)
                return;

            try
            {
                foreach (Item item in Game1.getFarm().getShippingBin(Game1.player))
                {
                    if (item is null)
                        continue;

                    string category = CategoryMapper.Map(item.Category);
                    this._open.Shipped[category] = this._open.Shipped.TryGetValue(category, out int count) ? count + item.Stack : item.Stack;

                    long value = item.sellToStorePrice() * (long)item.Stack;
                    this._open.ShippedValue[category] = this._open.ShippedValue.TryGetValue(category, out long oldValue) ? oldValue + value : value;
                }
            }
            catch (Exception ex)
            {
                this._monitor.Log($"Could not sample the shipping bin: {ex.Message}", LogLevel.Warn);
            }

            this.Save();
        }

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
                this._monitor.Log($"Could not save ledger history: {ex.Message}", LogLevel.Warn);
            }
        }

        private void CloseOpenDay()
        {
            if (this._open is null)
                return;

            DayRecord day = this._open;
            day.WalletEnd = Game1.player.Money;

            long earnedNow = (long)Game1.player.totalMoneyEarned;
            day.Earned = Math.Max(0L, earnedNow - day.EarnedStatStart);
            day.Spent = Math.Max(0L, day.Earned - day.Net);

            this._open = null;
            this.DayClosed?.Invoke(day);
        }

        private void Trim()
        {
            int keep = Math.Max(7, this._config().KeepDays);
            while (this._data.Days.Count > keep)
                this._data.Days.RemoveAt(0);
        }
    }
}

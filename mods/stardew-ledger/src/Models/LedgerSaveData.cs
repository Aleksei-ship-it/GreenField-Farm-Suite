using System;
using System.Collections.Generic;

namespace GreenField.Ledger.Models
{
    /// <summary>Persisted history. Stored through SMAPI's save-data API.</summary>
    public sealed class LedgerSaveData
    {
        public int Version { get; set; } = 2;

        public List<DayRecord> Days { get; set; } = new List<DayRecord>();
    }

    /// <summary>A single day's financial snapshot.</summary>
    public sealed class DayRecord
    {
        public int Year { get; set; }

        /// <summary>0 = spring, 1 = summer, 2 = fall, 3 = winter.</summary>
        public int Season { get; set; }

        public int Day { get; set; }

        public long WalletStart { get; set; }

        public long WalletEnd { get; set; }

        /// <summary>Value of the game's lifetime-earned stat at the start of the day.</summary>
        public long EarnedStatStart { get; set; }

        /// <summary>Gross income recorded by the game during this day.</summary>
        public long Earned { get; set; }

        /// <summary>Derived spending: gross income minus the actual wallet change.</summary>
        public long Spent { get; set; }

        /// <summary>Item counts in the shipping bin, grouped by category.</summary>
        public Dictionary<string, int> Shipped { get; set; } = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Estimated shipping value in gold, grouped by category.</summary>
        public Dictionary<string, long> ShippedValue { get; set; } = new Dictionary<string, long>(StringComparer.OrdinalIgnoreCase);

        /// <summary>Actual wallet change for the day.</summary>
        public long Net => this.WalletEnd - this.WalletStart;

        public string Label => $"{Core.SeasonNames.Get(this.Season)} {this.Day}";
    }
}

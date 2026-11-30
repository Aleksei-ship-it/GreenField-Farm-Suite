using GreenField.Diary.Core;

namespace GreenField.Diary.Models
{
    /// <summary>One finished farm day. All values are snapshots; nothing here changes the game.</summary>
    public sealed class DiaryDay
    {
        public int Year { get; set; }
        public int Season { get; set; }
        public int Day { get; set; }
        public string Weather { get; set; } = "sun";
        public long WalletStart { get; set; }
        public long WalletEnd { get; set; }
        public long Earned { get; set; }
        public long Net { get; set; }
        public int EnergyEnd { get; set; }
        public int EnergyMax { get; set; }
        public string TopCategory { get; set; } = "other";
        public long ShippedValue { get; set; }
        public int ShippedCount { get; set; }

        /// <summary>Short human date used in prose and headers.</summary>
        public string Label => SeasonNames.Get(this.Season) + " " + this.Day + ", Y" + this.Year;
    }
}

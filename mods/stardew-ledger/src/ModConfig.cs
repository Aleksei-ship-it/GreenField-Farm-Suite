namespace GreenField.Ledger
{
    /// <summary>User-editable settings, stored in config.json.</summary>
    public sealed class ModConfig
    {
        /// <summary>Key used to open and close the dashboard.</summary>
        public string ToggleKey { get; set; } = "L";

        /// <summary>Show a one-line summary when a new day starts.</summary>
        public bool ShowSummaryOnDayStart { get; set; } = true;

        /// <summary>Number of days shown in the chart.</summary>
        public int DaysToShow { get; set; } = 14;

        /// <summary>Show the shipping-bin category breakdown.</summary>
        public bool ShowCategories { get; set; } = true;

        /// <summary>UI scale multiplier.</summary>
        public float Scale { get; set; } = 1f;

        /// <summary>Maximum number of days kept in the save.</summary>
        public int KeepDays { get; set; } = 365;

        /// <summary>Optional daily net-profit target in gold. Set 0 to hide it.</summary>
        public long DailyGoal { get; set; } = 1000;

        /// <summary>Optional per-season net-profit target in gold. Set 0 to hide it.</summary>
        public long SeasonGoal { get; set; } = 20000;

        /// <summary>Show goal progress bars on the dashboard.</summary>
        public bool ShowGoals { get; set; } = true;

        /// <summary>Show the 28-day profit heatmap.</summary>
        public bool ShowHeatmap { get; set; } = true;
    }
}

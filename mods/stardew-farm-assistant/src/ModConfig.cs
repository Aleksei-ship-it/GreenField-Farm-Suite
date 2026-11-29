namespace GreenField.FarmAssistant
{
    /// <summary>User-editable settings, stored in config.json.</summary>
    public sealed class ModConfig
    {
        /// <summary>Print a short briefing when a new day starts.</summary>
        public bool ShowMorningBriefing { get; set; } = true;

        /// <summary>Remind the player to water crops when tomorrow is dry.</summary>
        public bool WateringReminder { get; set; } = true;

        /// <summary>Warn once when energy runs low in the evening.</summary>
        public bool LowEnergyWarning { get; set; } = true;

        /// <summary>Energy fraction (0..1) that triggers the warning.</summary>
        public double LowEnergyThreshold { get; set; } = 0.2;

        /// <summary>In-game time (HHMM) from which the warning can appear.</summary>
        public int WarningTime { get; set; } = 1900;
    }
}

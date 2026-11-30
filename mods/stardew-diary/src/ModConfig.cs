namespace GreenField.Diary
{
    /// <summary>User-editable settings, stored in config.json.</summary>
    public sealed class ModConfig
    {
        /// <summary>Key used to open and close the diary.</summary>
        public string ToggleKey { get; set; } = "K";

        /// <summary>Key used to switch the selected entry into postcard mode.</summary>
        public string PostcardKey { get; set; } = "P";

        /// <summary>Number of recent entries shown in the console report.</summary>
        public int DaysToShow { get; set; } = 14;

        /// <summary>Maximum number of days kept in the save.</summary>
        public int KeepDays { get; set; } = 365;

        /// <summary>UI scale multiplier.</summary>
        public float Scale { get; set; } = 1f;

        /// <summary>Show the energy line in the diary.</summary>
        public bool ShowEnergy { get; set; } = true;

        /// <summary>Show the shipping-bin line in the diary.</summary>
        public bool ShowShipments { get; set; } = true;
    }
}

namespace GreenField.Ledger.Core
{
    /// <summary>Season index helpers. No dependency on the game or SMAPI.</summary>
    public static class SeasonNames
    {
        public static int FromGameValue(string season)
        {
            switch ((season ?? string.Empty).ToLowerInvariant())
            {
                case "summer":
                    return 1;
                case "fall":
                case "autumn":
                    return 2;
                case "winter":
                    return 3;
                default:
                    return 0;
            }
        }

        public static string Get(int index)
        {
            switch (index)
            {
                case 1:
                    return "Summer";
                case 2:
                    return "Fall";
                case 3:
                    return "Winter";
                default:
                    return "Spring";
            }
        }
    }
}

using System.Collections.Generic;

namespace GreenField.Ledger.Core
{
    /// <summary>
    /// Maps Stardew's numeric item categories to stable translation keys.
    /// Keys (not display names) are stored in the save, so changing the game language
    /// never breaks old history. Item.Category IDs are stable across 1.6.
    /// </summary>
    public static class CategoryMapper
    {
        private static readonly Dictionary<int, string> Keys = new Dictionary<int, string>
        {
            [-2] = "gems",
            [-4] = "crops",
            [-5] = "fruit",
            [-6] = "cooking",
            [-7] = "crafting",
            [-8] = "craftables",
            [-9] = "hats",
            [-12] = "minerals",
            [-13] = "meat",
            [-14] = "metals",
            [-15] = "building",
            [-17] = "artisan",
            [-18] = "greens",
            [-19] = "fish",
            [-20] = "shellfish",
            [-21] = "seeds",
            [-22] = "flowers",
            [-23] = "forage",
            [-24] = "fertilizer",
            [-25] = "junk",
            [-26] = "resources",
            [-29] = "weapons",
            [-34] = "artifacts"
        };

        /// <summary>Returns a stable key such as <c>crops</c> or <c>other</c>.</summary>
        public static string Map(int category) => Keys.TryGetValue(category, out string? key) ? key : "other";

        public static IEnumerable<string> KnownKeys => Keys.Values;
    }
}

using System.Collections.Generic;

namespace GreenField.Diary.Models
{
    /// <summary>Persisted diary. Stored through SMAPI's save-data API.</summary>
    public sealed class DiarySaveData
    {
        public int Version { get; set; } = 1;

        public List<DiaryDay> Days { get; set; } = new List<DiaryDay>();
    }
}

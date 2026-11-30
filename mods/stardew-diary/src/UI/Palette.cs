using Microsoft.Xna.Framework;

namespace GreenField.Diary.UI
{
    /// <summary>Warm, low-contrast parchment palette. No texture assets required.</summary>
    public static class Palette
    {
        public static readonly Color Shadow = new Color(0, 0, 0, 110);
        public static readonly Color Background = new Color(26, 30, 27, 246);
        public static readonly Color Paper = new Color(38, 44, 38, 255);
        public static readonly Color Header = new Color(46, 53, 44, 255);
        public static readonly Color Card = new Color(52, 58, 49, 255);
        public static readonly Color Border = new Color(232, 196, 124, 255);
        public static readonly Color Divider = new Color(118, 126, 108, 160);
        public static readonly Color Title = new Color(255, 239, 200, 255);
        public static readonly Color Text = new Color(237, 237, 220, 255);
        public static readonly Color Muted = new Color(168, 178, 156, 255);
        public static readonly Color Positive = new Color(150, 214, 150, 255);
        public static readonly Color Negative = new Color(232, 150, 130, 255);
        public static readonly Color Accent = new Color(232, 196, 124, 255);

        public static Color Net(long value) => value >= 0 ? Positive : Negative;

        public static Color Mood(Core.DiaryMood mood)
        {
            return mood switch
            {
                Core.DiaryMood.Great => Accent,
                Core.DiaryMood.Good => Positive,
                Core.DiaryMood.Hard => Negative,
                _ => Muted
            };
        }
    }
}

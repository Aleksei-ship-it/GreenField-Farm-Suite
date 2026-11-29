using Microsoft.Xna.Framework;

namespace GreenField.Ledger.UI
{
    /// <summary>Single source of truth for the dashboard's colours.</summary>
    public static class Palette
    {
        public static readonly Color Shadow = new Color(0, 0, 0, 110);
        public static readonly Color Background = new Color(17, 23, 36, 244);
        public static readonly Color Header = new Color(24, 33, 51, 255);
        public static readonly Color Card = new Color(30, 40, 61, 255);
        public static readonly Color Border = new Color(224, 176, 92, 255);
        public static readonly Color Divider = new Color(88, 104, 132, 160);
        public static readonly Color Title = new Color(247, 231, 196, 255);
        public static readonly Color Text = new Color(224, 232, 245, 255);
        public static readonly Color Muted = new Color(148, 163, 188, 255);
        public static readonly Color Positive = new Color(122, 214, 154, 255);
        public static readonly Color Negative = new Color(232, 126, 126, 255);
        public static readonly Color Accent = new Color(224, 176, 92, 255);
        public static readonly Color ChartFill = new Color(122, 214, 154, 55);
        public static readonly Color Grid = new Color(88, 104, 132, 70);

        public static readonly Color[] Bars =
        {
            new Color(224, 176, 92, 255),
            new Color(122, 214, 154, 255),
            new Color(126, 176, 232, 255),
            new Color(196, 148, 222, 255),
            new Color(232, 152, 120, 255),
            new Color(140, 200, 200, 255)
        };

        public static Color Bar(int index) => Bars[index % Bars.Length];

        public static Color Net(long value) => value >= 0 ? Positive : Negative;
    }
}

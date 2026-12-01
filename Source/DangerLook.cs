using UnityEngine;

namespace ColonistSummary
{
    public static class DangerLook
    {
        public static Color Accent(Danger danger)
        {
            switch (danger)
            {
                case Danger.Losing: return Skin.Current.Red;
                case Danger.Close: return Skin.Current.Yellow;
                default: return Skin.Current.Green;
            }
        }

        public static Color Text(Danger danger)
        {
            switch (danger)
            {
                case Danger.Losing: return Skin.Current.TextRed;
                case Danger.Close: return Skin.Current.TextYellow;
                default: return Skin.Current.TextGreen;
            }
        }
    }
}

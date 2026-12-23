using MercanBahcesi.Core;
using UnityEngine;

namespace MercanBahcesi.Game
{
    /// <summary>All colours of the game in one place.</summary>
    public static class Palette
    {
        public static readonly Color Sea = new Color32(12, 52, 84, 255);
        public static readonly Color Board = new Color32(8, 36, 60, 255);
        public static readonly Color Card = new Color32(24, 88, 128, 255);
        public static readonly Color Button = new Color32(232, 112, 80, 255);
        public static readonly Color Shade = new Color32(4, 18, 32, 190);
        public static readonly Color Waste = new Color32(150, 150, 142, 255);
        public static readonly Color HeavyWaste = new Color32(98, 100, 104, 255);
        public static readonly Color Current = new Color32(210, 244, 255, 255);
        public static readonly Color Bubble = new Color32(150, 230, 255, 255);

        public static Color Of(CoralColor color)
        {
            switch (color)
            {
                case CoralColor.Red: return new Color32(240, 86, 92, 255);
                case CoralColor.Yellow: return new Color32(250, 200, 70, 255);
                case CoralColor.Green: return new Color32(84, 200, 130, 255);
                case CoralColor.Blue: return new Color32(70, 150, 240, 255);
                default: return new Color32(176, 112, 230, 255);
            }
        }
    }
}

using ReefBloom.Core;
using UnityEngine;

namespace ReefBloom.Game
{
    /// <summary>All colours of the game in one place.</summary>
    public static class Palette
    {
        public static readonly Color Surface = new Color32(38, 142, 178, 255);
        public static readonly Color Deep = new Color32(8, 40, 82, 255);
        public static readonly Color Sand = new Color32(224, 196, 140, 255);
        public static readonly Color Board = new Color32(5, 30, 62, 215);
        public static readonly Color Card = new Color32(20, 84, 128, 255);
        public static readonly Color Button = new Color32(240, 112, 82, 255);
        public static readonly Color Shade = new Color32(4, 18, 40, 170);
        public static readonly Color Label = new Color32(170, 220, 240, 255);
        public static readonly Color StarOn = new Color32(255, 208, 74, 255);
        public static readonly Color StarOff = new Color32(12, 58, 94, 255);
        public static readonly Color Waste = new Color32(176, 140, 100, 255);
        public static readonly Color HeavyWaste = new Color32(120, 128, 140, 255);
        public static readonly Color Current = new Color32(214, 246, 255, 255);
        public static readonly Color Bubble = new Color32(140, 224, 255, 255);

        public static Color Of(CoralColor color)
        {
            switch (color)
            {
                case CoralColor.Red: return new Color32(255, 96, 104, 255);
                case CoralColor.Yellow: return new Color32(255, 206, 70, 255);
                case CoralColor.Green: return new Color32(84, 214, 132, 255);
                case CoralColor.Blue: return new Color32(76, 160, 255, 255);
                default: return new Color32(194, 124, 246, 255);
            }
        }

        /// <summary>Colour of the pieces that fly away when an item is destroyed.</summary>
        public static Color Of(BoardItem item) => item is CoralItem coral ? Of(coral.Color) : item is WasteItem ? Waste : Bubble;
    }
}

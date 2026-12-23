using System;
using System.Collections.Generic;
using MercanBahcesi.Core;
using UnityEngine;

namespace MercanBahcesi.Game
{
    public readonly struct ItemLook
    {
        public Sprite Sprite { get; }
        public Color Color { get; }

        public ItemLook(Sprite sprite, Color color)
        {
            Sprite = sprite;
            Color = color;
        }
    }

    /// <summary>
    /// Draws the sprites in code, so the project has no external art.
    /// Every coral colour has its own shape, so the game doesn't depend on colour vision.
    /// </summary>
    public sealed class SpriteLibrary
    {
        private const int Size = 128;

        private readonly Dictionary<CoralColor, Sprite> _corals;
        private readonly Sprite _waste;
        private readonly Sprite _currentHorizontal;
        private readonly Sprite _currentVertical;
        private readonly Sprite _bubble;

        public Sprite Panel { get; }

        public SpriteLibrary()
        {
            // Shapes are signed distances: negative inside, positive outside. Coordinates go from -1 to 1.
            _corals = new Dictionary<CoralColor, Sprite>
            {
                { CoralColor.Red, Draw(p => p.magnitude - 0.9f) },
                { CoralColor.Yellow, Draw(p => Wavy(p, 5, 0.75f, 0.18f)) },
                { CoralColor.Green, Draw(p => Polygon(p + new Vector2(0f, 0.25f), 3, 0.5f)) },
                { CoralColor.Blue, Draw(p => (Mathf.Abs(p.x) + Mathf.Abs(p.y) - 0.92f) * 0.7f) },
                { CoralColor.Purple, Draw(p => Polygon(p, 6, 0.8f)) }
            };
            _waste = Draw(p => Mathf.Max(RoundedBox(p, 0.86f, 0.2f), 0.09f - Mathf.Abs(Mathf.Abs(p.x) - Mathf.Abs(p.y))));
            _bubble = Draw(p => Mathf.Min(Mathf.Abs(p.magnitude - 0.78f) - 0.13f, (p - new Vector2(-0.25f, 0.28f)).magnitude - 0.2f));
            _currentHorizontal = Draw(DoubleArrow);
            _currentVertical = Draw(p => DoubleArrow(new Vector2(p.y, p.x)));
            Panel = Draw(p => RoundedBox(p, 1f, 0.4f), Size * 0.3f);
        }

        public ItemLook LookOf(BoardItem item)
        {
            switch (item)
            {
                case CoralItem coral: return LookOf(coral.Color);
                case WasteItem waste: return new ItemLook(_waste, waste.Health > 1 ? Palette.HeavyWaste : Palette.Waste);
                case CurrentItem current: return new ItemLook(current.IsHorizontal ? _currentHorizontal : _currentVertical, Palette.Current);
                case BubbleItem _: return new ItemLook(_bubble, Palette.Bubble);
                default: throw new ArgumentException($"No sprite for {item?.GetType().Name}.", nameof(item));
            }
        }

        public ItemLook LookOf(Goal goal)
        {
            switch (goal)
            {
                case CollectCoralGoal coral: return LookOf(coral.Color);
                case CleanWasteGoal _: return new ItemLook(_waste, Palette.Waste);
                default: throw new ArgumentException($"No sprite for {goal?.GetType().Name}.", nameof(goal));
            }
        }

        private ItemLook LookOf(CoralColor color) => new ItemLook(_corals[color], Palette.Of(color));

        private static Sprite Draw(Func<Vector2, float> distance, float border = 0f)
        {
            var pixels = new Color32[Size * Size];
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    var point = new Vector2((x + 0.5f) / Size * 2f - 1f, (y + 0.5f) / Size * 2f - 1f);
                    float alpha = Mathf.Clamp01(0.5f - distance(point) * Size * 0.5f);
                    pixels[y * Size + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
                }
            }

            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            texture.SetPixels32(pixels);
            texture.Apply();
            return Sprite.Create(texture, new Rect(0f, 0f, Size, Size), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, Vector4.one * border);
        }

        private static float RoundedBox(Vector2 p, float halfSize, float radius)
        {
            float x = Mathf.Abs(p.x) - halfSize + radius;
            float y = Mathf.Abs(p.y) - halfSize + radius;
            var outside = new Vector2(Mathf.Max(x, 0f), Mathf.Max(y, 0f));
            return outside.magnitude + Mathf.Min(Mathf.Max(x, y), 0f) - radius;
        }

        private static float Polygon(Vector2 p, int sides, float innerRadius)
        {
            float step = Mathf.PI * 2f / sides;
            float angle = Mathf.Atan2(p.x, -p.y);
            return Mathf.Cos(Mathf.Round(angle / step) * step - angle) * p.magnitude - innerRadius;
        }

        private static float Wavy(Vector2 p, int waves, float radius, float depth) =>
            (p.magnitude - radius - depth * Mathf.Cos(waves * Mathf.Atan2(p.x, p.y))) * 0.75f;

        private static float DoubleArrow(Vector2 p)
        {
            float x = Mathf.Abs(p.x);
            float y = Mathf.Abs(p.y);
            float head = Mathf.Max((x + y - 0.92f) * 0.7f, 0.4f - x);
            float shaft = Mathf.Max(x - 0.5f, y - 0.16f);
            return Mathf.Min(head, shaft);
        }
    }
}

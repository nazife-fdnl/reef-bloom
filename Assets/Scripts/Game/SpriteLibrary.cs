using System;
using System.Collections.Generic;
using ReefBloom.Core;
using UnityEngine;

namespace ReefBloom.Game
{
    /// <summary>
    /// All sprites of the game, drawn in code, so the project has no external art.
    /// Every coral colour has its own shape, so the game doesn't depend on colour vision.
    /// </summary>
    public sealed class SpriteLibrary
    {
        private readonly Dictionary<CoralColor, Sprite> _corals;
        private readonly Sprite _waste;
        private readonly Sprite _heavyWaste;
        private readonly Sprite _currentHorizontal;
        private readonly Sprite _currentVertical;

        public Sprite Panel { get; }
        public Sprite Dot { get; }
        public Sprite Star { get; }
        public Sprite Bubble { get; }
        public Sprite SoundOn { get; }
        public Sprite SoundOff { get; }
        public Sprite Water { get; }
        public Sprite Ray { get; }
        public IReadOnlyList<Sprite> Plants { get; }

        public SpriteLibrary()
        {
            var topLeft = new Vector2(-0.32f, 0.48f);
            _corals = new Dictionary<CoralColor, Sprite>
            {
                { CoralColor.Red, SpritePainter.Solid(p => p.magnitude - 0.9f, Palette.Of(CoralColor.Red), BrainGrooves, topLeft) },
                { CoralColor.Yellow, SpritePainter.Solid(p => Shapes.Wavy(p, 5, 0.72f, 0.2f), Palette.Of(CoralColor.Yellow), StarfishDots, new Vector2(-0.1f, 0.52f)) },
                { CoralColor.Green, SpritePainter.Solid(Shapes.Fan, Palette.Of(CoralColor.Green), FanRibs, new Vector2(-0.3f, 0.45f)) },
                { CoralColor.Blue, SpritePainter.Solid(p => Shapes.Diamond(p, 0.95f), Palette.Of(CoralColor.Blue), DiamondFacets, new Vector2(-0.2f, 0.38f)) },
                { CoralColor.Purple, SpritePainter.Solid(p => Shapes.Wavy(p, 8, 0.8f, 0.1f), Palette.Of(CoralColor.Purple), FlowerCenter, topLeft) }
            };

            _waste = SpritePainter.Solid(p => Shapes.RoundedBox(p, 0.84f, 0.24f), Palette.Waste, CrateCross, new Vector2(-0.4f, 0.62f));
            _heavyWaste = SpritePainter.Solid(p => Shapes.RoundedBox(p, 0.88f, 0.16f), Palette.HeavyWaste, MetalPlates, new Vector2(-0.4f, 0.64f));
            _currentHorizontal = SpritePainter.Solid(Shapes.DoubleArrow, Palette.Current, NoPattern, new Vector2(-0.6f, 0.14f));
            _currentVertical = SpritePainter.Solid(p => Shapes.DoubleArrow(new Vector2(p.y, p.x)), Palette.Current, NoPattern, new Vector2(-0.12f, 0.6f));

            Panel = SpritePainter.Flat(p => Shapes.RoundedBox(p, 1f, 0.4f), 0.3f);
            Dot = SpritePainter.Flat(p => p.magnitude - 0.9f);
            Star = SpritePainter.Flat(p => Shapes.Wavy(p, 5, 0.66f, 0.24f));
            Bubble = SpritePainter.Bubble(Palette.Bubble);
            SoundOn = SpritePainter.Flat(p => Mathf.Min(Shapes.Speaker(p), SoundWaves(p)));
            SoundOff = SpritePainter.Flat(p => Mathf.Min(Shapes.Speaker(p), Cross(p - new Vector2(0.55f, 0f))));
            Water = SpritePainter.Gradient(Palette.Surface, Palette.Deep);
            Ray = SpritePainter.Ray();
            Plants = new[]
            {
                Plant(Branches, NoPattern, CoralColor.Red),
                Plant(Seaweed, NoPattern, CoralColor.Green),
                Plant(Tubes, NoPattern, CoralColor.Yellow),
                Plant(Branches, NoPattern, CoralColor.Purple),
                Plant(Shapes.Fan, FanRibs, CoralColor.Blue)
            };
        }

        public Sprite Of(BoardItem item)
        {
            switch (item)
            {
                case CoralItem coral: return _corals[coral.Color];
                case WasteItem waste: return waste.Health > 1 ? _heavyWaste : _waste;
                case CurrentItem current: return current.IsHorizontal ? _currentHorizontal : _currentVertical;
                case BubbleItem _: return Bubble;
                default: throw new ArgumentException($"No sprite for {item?.GetType().Name}.", nameof(item));
            }
        }

        public Sprite Of(Goal goal)
        {
            switch (goal)
            {
                case CollectCoralGoal coral: return _corals[coral.Color];
                case CleanWasteGoal _: return _waste;
                default: throw new ArgumentException($"No sprite for {goal?.GetType().Name}.", nameof(goal));
            }
        }

        private static Sprite Plant(Func<Vector2, float> shape, Func<Vector2, float> pattern, CoralColor color) =>
            SpritePainter.Solid(shape, Palette.Of(color), pattern, new Vector2(-5f, -5f));

        // Patterns: 0 is plain, 1 is a dark groove.

        private static float NoPattern(Vector2 p) => 0f;

        private static float BrainGrooves(Vector2 p) =>
            Mathf.Clamp01(Mathf.Sin(p.x * 11f + 2.2f * Mathf.Sin(p.y * 6f)) * 3f - 1.6f);

        private static float StarfishDots(Vector2 p)
        {
            float step = Mathf.PI * 2f / 5f;
            float angle = Mathf.Atan2(p.x, p.y);
            angle -= Mathf.Round(angle / step) * step;
            var arm = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle)) * p.magnitude;
            float nearest = Mathf.Min(arm.magnitude - 0.09f, Mathf.Min((arm - new Vector2(0f, 0.32f)).magnitude - 0.075f, (arm - new Vector2(0f, 0.58f)).magnitude - 0.055f));
            return Mathf.Clamp01(-nearest * 40f) * 1.3f;
        }

        private static float FanRibs(Vector2 p)
        {
            float angle = Mathf.Atan2(p.x, p.y + 0.82f);
            return Mathf.Clamp01(Mathf.Cos(angle * 26f) * 3f - 1.7f);
        }

        private static float DiamondFacets(Vector2 p)
        {
            float inner = Mathf.Abs(p.x) + Mathf.Abs(p.y);
            if (inner < 0.46f) return 0f;
            return p.x + p.y > 0f ? 0.35f : 0.85f;
        }

        private static float FlowerCenter(Vector2 p)
        {
            float ring = Mathf.Clamp01(1f - Mathf.Abs(p.magnitude - 0.34f) / 0.07f);
            float petals = p.magnitude > 0.42f ? Mathf.Clamp01(-Mathf.Cos(8f * Mathf.Atan2(p.x, p.y)) * 3f - 1.9f) : 0f;
            return Mathf.Max(ring, petals);
        }

        private static float CrateCross(Vector2 p) =>
            Mathf.Clamp01((0.1f - Mathf.Abs(Mathf.Abs(p.x) - Mathf.Abs(p.y))) * 30f) * 1.5f;

        private static float MetalPlates(Vector2 p)
        {
            float seams = Mathf.Max(0.05f - Mathf.Abs(p.y - 0.3f), 0.05f - Mathf.Abs(p.y + 0.3f));
            var corner = new Vector2(Mathf.Abs(p.x) - 0.62f, Mathf.Abs(p.y) - 0.6f);
            return Mathf.Clamp01(Mathf.Max(seams, 0.08f - corner.magnitude) * 40f) * 1.6f;
        }

        private static float SoundWaves(Vector2 p)
        {
            var offset = p - new Vector2(0.05f, 0f);
            float rings = Mathf.Min(Mathf.Abs(offset.magnitude - 0.4f), Mathf.Abs(offset.magnitude - 0.72f)) - 0.07f;
            return Mathf.Max(rings, Mathf.Abs(offset.y) - offset.x * 0.9f);
        }

        private static float Cross(Vector2 p) => Mathf.Min(
            Shapes.Capsule(p, new Vector2(-0.25f, -0.25f), new Vector2(0.25f, 0.25f), 0.08f),
            Shapes.Capsule(p, new Vector2(-0.25f, 0.25f), new Vector2(0.25f, -0.25f), 0.08f));

        private static float Branches(Vector2 p) => Shapes.Union(p,
            q => Shapes.Capsule(q, new Vector2(0f, -1.1f), new Vector2(0f, 0.72f), 0.15f),
            q => Shapes.Capsule(q, new Vector2(0f, -0.6f), new Vector2(-0.6f, 0.05f), 0.13f),
            q => Shapes.Capsule(q, new Vector2(-0.6f, 0.05f), new Vector2(-0.68f, 0.5f), 0.12f),
            q => Shapes.Capsule(q, new Vector2(0f, -0.25f), new Vector2(0.55f, 0.25f), 0.13f),
            q => Shapes.Capsule(q, new Vector2(0.55f, 0.25f), new Vector2(0.62f, 0.74f), 0.12f),
            q => Shapes.Capsule(q, new Vector2(0f, 0.2f), new Vector2(-0.3f, 0.6f), 0.11f));

        private static float Seaweed(Vector2 p)
        {
            float Blade(float x, float height, float phase)
            {
                float center = x + 0.1f * Mathf.Sin(p.y * 5f + phase);
                float width = 0.15f * Mathf.Clamp01((height - p.y) * 1.2f);
                return Mathf.Max(Mathf.Abs(p.x - center) - width, p.y - height) * 0.8f;
            }
            return Mathf.Min(Blade(0f, 0.95f, 0f), Mathf.Min(Blade(-0.48f, 0.45f, 1.5f), Blade(0.48f, 0.62f, 3f)));
        }

        private static float Tubes(Vector2 p)
        {
            float Tube(float x, float height, float radius) => Mathf.Max(
                Shapes.Capsule(p, new Vector2(x * 0.6f, -1.2f), new Vector2(x, height), radius),
                -Shapes.Circle(p, new Vector2(x, height + radius * 0.55f), radius * 0.55f));
            return Mathf.Min(Tube(0f, 0.62f, 0.24f), Mathf.Min(Tube(-0.6f, 0.1f, 0.2f), Tube(0.6f, 0.3f, 0.2f)));
        }
    }
}

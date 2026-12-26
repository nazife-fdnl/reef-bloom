using System;
using UnityEngine;

namespace ReefBloom.Game
{
    /// <summary>Turns shapes into sprites, with light from the top left.</summary>
    public static class SpritePainter
    {
        private const int Size = 160;

        /// <summary>A flat white sprite. Its colour is given by the Image that shows it.</summary>
        public static Sprite Flat(Func<Vector2, float> shape, float border = 0f) =>
            Draw(p => new Color(1f, 1f, 1f, Coverage(shape(p))), border);

        /// <summary>A coloured sprite with volume. The pattern goes from 0 (plain) to 1 (dark groove).</summary>
        public static Sprite Solid(Func<Vector2, float> shape, Color color, Func<Vector2, float> pattern, Vector2 gloss) => Draw(p =>
        {
            float distance = shape(p);
            float alpha = Coverage(distance);
            if (alpha <= 0f) return Color.clear;

            float light = 1f + 0.2f * p.y - 0.07f * p.x;
            float rim = Mathf.Clamp01(1f + distance / 0.17f);
            light *= 1f - 0.38f * rim * rim;
            light *= 1f - 0.24f * Mathf.Clamp01(pattern(p));

            var spot = p - gloss;
            float shine = Mathf.Clamp01(1f - new Vector2(spot.x / 0.24f, spot.y / 0.13f).magnitude);
            var lit = new Color(Mathf.Clamp01(color.r * light), Mathf.Clamp01(color.g * light), Mathf.Clamp01(color.b * light), 1f);
            lit = Color.Lerp(lit, Color.white, Mathf.Clamp01(shine * 1.6f) * 0.6f);
            lit.a = alpha;
            return lit;
        });

        public static Sprite Bubble(Color color) => Draw(p =>
        {
            float radius = p.magnitude;
            float alpha = Coverage(radius - 0.9f);
            if (alpha <= 0f) return Color.clear;

            float rim = Mathf.Clamp01((radius - 0.45f) / 0.42f);
            float shine = Mathf.Clamp01(1f - ((p - new Vector2(-0.34f, 0.38f)).magnitude - 0.1f) / 0.12f);
            float glow = Mathf.Clamp01(1f - ((p - new Vector2(0.36f, -0.42f)).magnitude - 0.03f) / 0.1f) * 0.6f;
            float white = Mathf.Max(shine, glow);
            var result = Color.Lerp(color, Color.white, white);
            result.a = alpha * Mathf.Max(0.22f + 0.7f * rim * rim, white);
            return result;
        });

        public static Sprite Gradient(Color top, Color bottom) =>
            Draw(p => Color.Lerp(bottom, top, Mathf.Clamp01(p.y * 0.5f + 0.5f)));

        /// <summary>A light ray: soft on both sides and fading out at the bottom.</summary>
        public static Sprite Ray() => Draw(p =>
        {
            float side = 1f - Mathf.Abs(p.x);
            return new Color(1f, 1f, 1f, side * side * Mathf.Clamp01(p.y * 0.5f + 0.5f));
        });

        private static float Coverage(float distance) => Mathf.Clamp01(0.5f - distance * Size * 0.5f);

        private static Sprite Draw(Func<Vector2, Color> paint, float border = 0f)
        {
            var pixels = new Color[Size * Size];
            for (int y = 0; y < Size; y++)
                for (int x = 0; x < Size; x++)
                    pixels[y * Size + x] = paint(new Vector2((x + 0.5f) / Size * 2f - 1f, (y + 0.5f) / Size * 2f - 1f));

            // Mipmaps keep the edges smooth when the game runs in a small window.
            var texture = new Texture2D(Size, Size, TextureFormat.RGBA32, border <= 0f)
            {
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Trilinear
            };
            texture.SetPixels(pixels);
            texture.Apply();

            return Sprite.Create(texture, new Rect(0f, 0f, Size, Size), new Vector2(0.5f, 0.5f), 100f, 0,
                SpriteMeshType.FullRect, Vector4.one * (border * Size));
        }
    }
}

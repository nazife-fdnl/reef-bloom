using System;
using UnityEngine;

namespace ReefBloom.Game
{
    /// <summary>
    /// Signed distance functions: negative inside the shape, positive outside.
    /// Coordinates go from -1 to 1.
    /// </summary>
    public static class Shapes
    {
        public static float Circle(Vector2 p, Vector2 center, float radius) => (p - center).magnitude - radius;

        public static float Diamond(Vector2 p, float size) => (Mathf.Abs(p.x) + Mathf.Abs(p.y) - size) * 0.7f;

        /// <summary>A circle with waves on its edge: a starfish with few waves, a flower with many.</summary>
        public static float Wavy(Vector2 p, int waves, float radius, float depth) =>
            (p.magnitude - radius - depth * Mathf.Cos(waves * Mathf.Atan2(p.x, p.y))) * 0.75f;

        public static float RoundedBox(Vector2 p, float halfSize, float radius)
        {
            float x = Mathf.Abs(p.x) - halfSize + radius;
            float y = Mathf.Abs(p.y) - halfSize + radius;
            var outside = new Vector2(Mathf.Max(x, 0f), Mathf.Max(y, 0f));
            return outside.magnitude + Mathf.Min(Mathf.Max(x, y), 0f) - radius;
        }

        /// <summary>A thick line with round ends.</summary>
        public static float Capsule(Vector2 p, Vector2 from, Vector2 to, float radius)
        {
            var line = to - from;
            var offset = p - from;
            float t = Mathf.Clamp01((offset.x * line.x + offset.y * line.y) / (line.x * line.x + line.y * line.y));
            return (offset - line * t).magnitude - radius;
        }

        /// <summary>A sea fan: a slice of a circle that opens upwards.</summary>
        public static float Fan(Vector2 p)
        {
            var offset = p - new Vector2(0f, -0.82f);
            float angle = Mathf.Abs(Mathf.Atan2(offset.x, offset.y));
            float radius = offset.magnitude;
            float edge = 1.58f + 0.05f * Mathf.Cos(angle * 16f);
            float side = (angle - 0.6f) * radius - 0.06f;
            return Mathf.Max(radius - edge, side) * 0.9f;
        }

        public static float DoubleArrow(Vector2 p)
        {
            float x = Mathf.Abs(p.x);
            float y = Mathf.Abs(p.y);
            float head = Mathf.Max((x + y - 0.92f) * 0.7f, 0.4f - x);
            float shaft = Mathf.Max(x - 0.5f, y - 0.16f);
            return Mathf.Min(head, shaft);
        }

        public static float Speaker(Vector2 p)
        {
            float box = Mathf.Max(Mathf.Abs(p.x + 0.55f) - 0.2f, Mathf.Abs(p.y) - 0.25f);
            float cone = Mathf.Max(Mathf.Abs(p.x + 0.22f) - 0.26f, Mathf.Abs(p.y) - 0.45f - p.x * 0.7f);
            return Mathf.Min(box, cone);
        }

        public static float Union(Vector2 p, params Func<Vector2, float>[] shapes)
        {
            float distance = float.MaxValue;
            foreach (var shape in shapes) distance = Mathf.Min(distance, shape(p));
            return distance;
        }
    }
}

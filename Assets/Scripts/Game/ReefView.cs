using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ReefBloom.Game
{
    /// <summary>The sea behind the board. The reef on the sea floor grows as the goals are completed.</summary>
    public sealed class ReefView : MonoBehaviour
    {
        private const int PlantCount = 9;
        private const int BubbleCount = 12;
        private const float SmallScale = 0.32f;
        private const float GrowthPerSecond = 0.7f;
        private const float HalfWidth = 620f;
        private const float HalfHeight = 1250f;

        private readonly List<RectTransform> _plants = new List<RectTransform>();
        private readonly List<RectTransform> _bubbles = new List<RectTransform>();
        private readonly List<Image> _rays = new List<Image>();
        private float _growth;
        private float _targetGrowth;

        public static ReefView Create(Transform parent, SpriteLibrary sprites)
        {
            var root = UiFactory.CreateRect("Reef", parent);
            UiFactory.Stretch(root);

            var view = root.gameObject.AddComponent<ReefView>();
            view.Build(root, sprites);
            return view;
        }

        /// <summary>Sets how much of the reef has grown, from 0 to 1. The plants grow towards it smoothly.</summary>
        public void SetGrowth(float growth) => _targetGrowth = Mathf.Clamp01(growth);

        private void Build(RectTransform root, SpriteLibrary sprites)
        {
            UiFactory.Stretch(UiFactory.CreateImage("Water", root, sprites.Water, Color.white).rectTransform);

            for (int i = 0; i < 4; i++)
            {
                var ray = UiFactory.CreateImage("Ray", root, sprites.Ray, Color.white);
                ray.rectTransform.anchoredPosition = new Vector2(-420f + i * 290f, 420f);
                ray.rectTransform.sizeDelta = new Vector2(150f + 60f * (i % 2), 1700f);
                ray.transform.localRotation = Quaternion.Euler(0f, 0f, -14f + i * 3f);
                _rays.Add(ray);
            }

            for (int i = 0; i < BubbleCount; i++)
            {
                var bubble = UiFactory.CreateImage("Bubble", root, sprites.Bubble, new Color(1f, 1f, 1f, 0.45f)).rectTransform;
                bubble.sizeDelta = Vector2.one * (22f + 9f * (i % 5));
                bubble.anchoredPosition = new Vector2(-HalfWidth + 2f * HalfWidth * i / (BubbleCount - 1), Random.Range(-HalfHeight, HalfHeight));
                _bubbles.Add(bubble);
            }

            for (int i = 0; i < PlantCount; i++)
            {
                var plant = UiFactory.CreateImage("Plant", root, sprites.Plants[i % sprites.Plants.Count], Color.white).rectTransform;
                AttachToFloor(plant, -560f + 140f * i, 26f);
                plant.sizeDelta = new Vector2(210f, 250f + 50f * (i * 2 % 3));
                _plants.Add(plant);
            }

            var sand = UiFactory.CreateImage("Sand", root, sprites.Panel, Palette.Sand);
            sand.type = Image.Type.Sliced;
            AttachToFloor(sand.rectTransform, 0f, -70f);
            sand.rectTransform.sizeDelta = new Vector2(2600f, 130f);

            Grow(0f);
        }

        private static void AttachToFloor(RectTransform rect, float x, float y)
        {
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(x, y);
        }

        private void Update()
        {
            Grow(Mathf.MoveTowards(_growth, _targetGrowth, GrowthPerSecond * Time.deltaTime));

            for (int i = 0; i < _bubbles.Count; i++)
            {
                var position = _bubbles[i].anchoredPosition;
                position.y += (60f + 14f * (i % 4)) * Time.deltaTime;
                position.x += Mathf.Sin(Time.time * 1.5f + i) * 16f * Time.deltaTime;
                if (position.y > HalfHeight) position.y = -HalfHeight;
                _bubbles[i].anchoredPosition = position;
            }

            for (int i = 0; i < _rays.Count; i++)
                _rays[i].color = new Color(1f, 1f, 1f, 0.12f + 0.06f * Mathf.Sin(Time.time * 0.6f + i * 1.7f));
        }

        /// <summary>Plants grow one after another, and sway in the water.</summary>
        private void Grow(float growth)
        {
            _growth = growth;
            for (int i = 0; i < _plants.Count; i++)
            {
                float delay = 0.4f * (i * 4 % PlantCount) / PlantCount;
                float amount = Mathf.Clamp01((growth - delay) / (1f - 0.4f));
                float scale = Mathf.Lerp(SmallScale, 1f, amount * amount * (3f - 2f * amount));
                _plants[i].localScale = Vector3.one * scale;
                _plants[i].localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 0.9f + i) * 3f);
            }
        }
    }
}

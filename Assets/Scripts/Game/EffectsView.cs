using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace ReefBloom.Game
{
    /// <summary>Small pieces that fly away from a blast. They are pooled, like the items.</summary>
    public sealed class EffectsView : MonoBehaviour
    {
        private const float Lifetime = 0.55f;
        private const float Gravity = 1500f;
        private const int MaxParticles = 160;

        private sealed class Particle
        {
            public Image Image;
            public Vector2 Velocity;
            public Color Color;
            public float Age;
        }

        private readonly List<Particle> _alive = new List<Particle>();
        private readonly Stack<Particle> _pool = new Stack<Particle>();
        private SpriteLibrary _sprites;

        public static EffectsView Create(Transform parent, SpriteLibrary sprites, Vector2 position)
        {
            var root = UiFactory.CreateRect("Effects", parent);
            root.anchoredPosition = position;

            var view = root.gameObject.AddComponent<EffectsView>();
            view._sprites = sprites;
            return view;
        }

        public void Burst(Vector2 position, Color color, int count)
        {
            for (int i = 0; i < count && _alive.Count < MaxParticles; i++)
            {
                var particle = _pool.Count > 0 ? _pool.Pop() : new Particle { Image = UiFactory.CreateImage("Piece", transform, _sprites.Dot, color) };
                float angle = Random.Range(0f, Mathf.PI * 2f);

                particle.Color = color;
                particle.Age = 0f;
                particle.Velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * Random.Range(160f, 520f) + new Vector2(0f, 220f);
                particle.Image.color = color;
                particle.Image.rectTransform.anchoredPosition = position;
                particle.Image.rectTransform.sizeDelta = Vector2.one * Random.Range(14f, 34f);
                particle.Image.gameObject.SetActive(true);
                _alive.Add(particle);
            }
        }

        private void Update()
        {
            for (int i = _alive.Count - 1; i >= 0; i--)
            {
                var particle = _alive[i];
                particle.Age += Time.deltaTime;
                if (particle.Age >= Lifetime)
                {
                    particle.Image.gameObject.SetActive(false);
                    _alive.RemoveAt(i);
                    _pool.Push(particle);
                    continue;
                }

                particle.Velocity += new Vector2(0f, -Gravity * Time.deltaTime);
                particle.Image.rectTransform.anchoredPosition += particle.Velocity * Time.deltaTime;

                var color = particle.Color;
                color.a = 1f - particle.Age / Lifetime;
                particle.Image.color = color;
            }
        }
    }
}

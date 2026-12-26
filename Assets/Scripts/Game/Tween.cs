using System;
using System.Collections;
using UnityEngine;

namespace ReefBloom.Game
{
    /// <summary>Small helpers for coroutine animations.</summary>
    public static class Tween
    {
        /// <summary>Calls step with a value going from 0 to 1. The last call is always exactly 1.</summary>
        public static IEnumerator Animate(float duration, Action<float> step)
        {
            for (float time = 0f; time < duration; time += Time.deltaTime)
            {
                step(time / duration);
                yield return null;
            }
            step(1f);
        }

        /// <summary>Goes slightly past the target and comes back. Returns 0 at 0 and 1 at 1.</summary>
        public static float EaseOutBack(float t)
        {
            const float overshoot = 1.1f;
            float u = t - 1f;
            return 1f + (overshoot + 1f) * u * u * u + overshoot * u * u;
        }
    }
}

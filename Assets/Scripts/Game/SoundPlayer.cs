using System;
using UnityEngine;

namespace ReefBloom.Game
{
    /// <summary>Plays the sound effects. The sounds are generated in code, like the sprites.</summary>
    public sealed class SoundPlayer : MonoBehaviour
    {
        private const string MutedKey = "muted";
        private const int SampleRate = 44100;

        private AudioSource _source;
        private AudioClip _pop;
        private AudioClip _blast;
        private AudioClip _reward;
        private AudioClip _invalid;
        private AudioClip _win;
        private AudioClip _lose;

        public bool IsMuted { get; private set; }

        private void Awake()
        {
            _source = gameObject.AddComponent<AudioSource>();
            IsMuted = PlayerPrefs.GetInt(MutedKey, 0) == 1;

            _pop = Generate("Pop", 0.12f, t => Tone(t, 420f + 3200f * t) * Fade(t, 0.12f));
            _blast = Generate("Blast", 0.4f, t => (Tone(t, 150f - 200f * t) + 0.6f * Noise(t)) * Fade(t, 0.4f));
            _reward = Melody("Reward", 0.07f, 659f, 784f, 1047f);
            _invalid = Generate("Invalid", 0.12f, t => 0.6f * Tone(t, 170f) * Fade(t, 0.12f));
            _win = Melody("Win", 0.13f, 523f, 659f, 784f, 1047f, 1319f);
            _lose = Melody("Lose", 0.2f, 440f, 392f, 330f);
        }

        /// <summary>Bigger groups sound higher.</summary>
        public void PlayPop(int groupSize) => Play(_pop, Mathf.Min(0.9f + 0.05f * groupSize, 1.6f));
        public void PlayBlast() => Play(_blast);
        public void PlayReward() => Play(_reward);
        public void PlayInvalid() => Play(_invalid);
        public void PlayWin() => Play(_win);
        public void PlayLose() => Play(_lose);

        public void ToggleMute()
        {
            IsMuted = !IsMuted;
            PlayerPrefs.SetInt(MutedKey, IsMuted ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void Play(AudioClip clip, float pitch = 1f)
        {
            if (IsMuted) return;
            _source.pitch = pitch;
            _source.PlayOneShot(clip, 0.5f);
        }

        private static AudioClip Melody(string name, float noteLength, params float[] notes)
        {
            float length = noteLength * notes.Length + 0.2f;
            return Generate(name, length, t =>
            {
                int index = Mathf.Min((int)(t / noteLength), notes.Length - 1);
                float time = t - index * noteLength;
                float noteEnd = index == notes.Length - 1 ? noteLength + 0.2f : noteLength;
                return 0.7f * Tone(time, notes[index]) * Fade(time, noteEnd);
            });
        }

        private static AudioClip Generate(string name, float length, Func<float, float> wave)
        {
            var samples = new float[(int)(length * SampleRate)];
            for (int i = 0; i < samples.Length; i++) samples[i] = Mathf.Clamp(wave((float)i / SampleRate), -1f, 1f);

            var clip = AudioClip.Create(name, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static float Tone(float time, float frequency)
        {
            float angle = 2f * Mathf.PI * frequency * time;
            return 0.75f * Mathf.Sin(angle) + 0.2f * Mathf.Sin(2f * angle);
        }

        /// <summary>Noise that changes 3000 times a second, so it sounds like water and not like hiss.</summary>
        private static float Noise(float time)
        {
            float value = Mathf.Sin((int)(time * 3000f) * 12.9898f) * 43758.55f;
            return 2f * (value - Mathf.Floor(value)) - 1f;
        }

        /// <summary>A quick start and a soft end, so there are no clicks.</summary>
        private static float Fade(float time, float length)
        {
            float end = Mathf.Clamp01(1f - time / length);
            return Mathf.Clamp01(time * 300f) * end * end;
        }
    }
}

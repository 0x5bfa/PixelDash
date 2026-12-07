using System;
using UnityEngine;

namespace PixelDash
{
    /// <summary>
    /// Small chiptune-style sound effects synthesised at start-up, so the game needs no audio files.
    /// </summary>
    public sealed class SoundEffects
    {
        private const int SampleRate = 44100;

        private readonly AudioSource _source;

        public SoundEffects(GameObject host)
        {
            _source = host.AddComponent<AudioSource>();
            _source.playOnAwake = false;

            Jump = Sweep("Jump", 0.12f, 320f, 760f, 0.25f);
            Coin = Notes("Coin", 0.045f, 0.3f, 1200f, 1600f, 2100f);
            Stomp = Sweep("Stomp", 0.1f, 520f, 140f, 0.35f);
            Hurt = Sweep("Hurt", 0.3f, 300f, 90f, 0.35f, vibrato: 30f);
            Heart = Notes("Heart", 0.07f, 0.3f, 523f, 784f, 1047f, 1319f);
            Start = Notes("Start", 0.08f, 0.25f, 392f, 523f, 659f);
            Clear = Notes("Clear", 0.11f, 0.3f, 392f, 494f, 587f, 784f, 0f, 784f, 988f);
            GameOver = Notes("GameOver", 0.16f, 0.3f, 330f, 294f, 262f, 196f);
        }

        public AudioClip Jump { get; }

        public AudioClip Coin { get; }

        public AudioClip Stomp { get; }

        public AudioClip Hurt { get; }

        public AudioClip Heart { get; }

        public AudioClip Start { get; }

        public AudioClip Clear { get; }

        public AudioClip GameOver { get; }

        public void Play(AudioClip clip)
        {
            _source.PlayOneShot(clip);
        }

        /// <summary>A square wave gliding from one pitch to another, fading out.</summary>
        private static AudioClip Sweep(string name, float duration, float from, float to, float volume, float vibrato = 0f)
        {
            return Synthesize(name, duration, volume, t =>
            {
                var progress = t / duration;
                var frequency = Mathf.Lerp(from, to, progress);
                if (vibrato > 0f)
                    frequency *= 1f + 0.06f * Mathf.Sin(t * vibrato * Mathf.PI * 2f);
                return frequency;
            });
        }

        /// <summary>A sequence of square-wave notes; a frequency of 0 is a rest.</summary>
        private static AudioClip Notes(string name, float noteLength, float volume, params float[] frequencies)
        {
            return Synthesize(name, noteLength * frequencies.Length, volume, t =>
            {
                var index = Math.Min((int)(t / noteLength), frequencies.Length - 1);
                return frequencies[index];
            }, noteLength);
        }

        private static AudioClip Synthesize(string name, float duration, float volume, Func<float, float> frequencyAt, float noteLength = 0f)
        {
            var samples = new float[Mathf.CeilToInt(duration * SampleRate)];
            var phase = 0f;

            for (var i = 0; i < samples.Length; i++)
            {
                var t = (float)i / SampleRate;
                var frequency = frequencyAt(t);
                phase = (phase + frequency / SampleRate) % 1f;

                // Fade each note (or the whole sound) out to avoid clicks.
                var local = noteLength > 0f ? t % noteLength / noteLength : t / duration;
                var envelope = 1f - local * 0.8f;
                if (noteLength > 0f && local > 0.92f)
                    envelope *= (1f - local) / 0.08f;

                samples[i] = frequency <= 0f ? 0f : (phase < 0.5f ? 1f : -1f) * volume * envelope;
            }

            var clip = AudioClip.Create(name, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}

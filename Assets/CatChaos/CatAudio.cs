using System.Collections.Generic;
using UnityEngine;

namespace CatChaos
{
    /// <summary>Small, pre-rendered one-shots. No streaming or work on the audio thread.</summary>
    public sealed class CatAudio : MonoBehaviour
    {
        const int Rate = 24000;
        const float Tau = 2 * Mathf.PI;
        readonly List<AudioClip> clips = new();
        readonly AudioClip[] accents = new AudioClip[5];
        AudioSource output;
        AudioClip meow, jump, swipe, thud, ceramic, fish, tick, safeEnd, caughtEnd;
        AudioClip door, alarm, scold, rustle;
        bool hitPending, broke;
        int highestCombo;
        double nextHit, nextMeow, nextTick;

        void Awake()
        {
            output = gameObject.AddComponent<AudioSource>();
            output.playOnAwake = false;
            output.spatialBlend = 0;
            output.loop = false;

            meow = Bake("Mrrrow", Voice());
            var spring = new Sound(.205f);
            spring.Glide(0, .18f, 245, 618, .65f, 9);
            spring.Glide(.012f, .147f, 492, 1046, .104f, 16);
            spring.Air(0, .063f, .26f, .42f, .08f);
            jump = Bake("Hop", spring);

            var wind = new Sound(.185f);
            wind.Air(0, .163f, .84f, .36f, .036f);
            wind.Air(.029f, .115f, .38f, .56f, .21f);
            wind.Glide(.033f, .147f, 379, 121, .105f, 11);
            swipe = Bake("Paw", wind);

            var wood = new Sound(.235f);
            wood.Glide(0, .164f, 231, 92, .68f, 28);
            wood.Glide(0, .105f, 449, 375, .27f, 41);
            wood.Air(0, .067f, .53f, .41f, .098f);
            wood.Glide(.088f, .117f, 197, 116, .203f, 34);
            thud = Bake("Tumble", wood);

            var shards = new Sound(.40f);
            shards.Air(0, .104f, .63f, .62f, .095f);
            shards.Glide(0, .105f, 259, 118, .37f, 27);
            shards.Note(.003f, 989, .28f, .37f);
            shards.Note(.024f, 1498, .185f, .19f);
            shards.Note(.082f, 1182, .23f, .18f);
            shards.Note(.139f, 1728, .19f, .094f);
            shards.Air(.09f, .137f, .176f, .47f, .14f);
            ceramic = Bake("Porcelain", shards);

            float[] tones = { 392, 440, 523.25f, 587.33f, 659.25f };
            for (int i = 0; i < tones.Length; i++)
            {
                var note = new Sound(.254f);
                note.Note(0, tones[i], .243f, .54f);
                accents[i] = Bake("Combo " + i, note);
            }

            var clock = new Sound(.13f);
            clock.Note(0, 698.46f, .113f, .58f);
            clock.Glide(0, .061f, 344, 262, .31f, 44);
            tick = Bake("Clock", clock);
            fish = Bake("Snack", Motif(.073f, 523.25f, 659.25f, 784, 1046.5f));
            safeEnd = Bake("Home", Motif(.126f, 392, 523.25f, 659.25f, 784, 659.25f, 1046.5f));
            door = Bake("Door chime", Motif(.24f, 784, 587.33f));
            alarm = Bake("Spotted", Motif(.081f, 440, 554.37f, 659.25f, 880));
            scold = Bake("Caught", Motif(.132f, 392, 329.63f, 220));
            var crinkle = new Sound(.275f);
            crinkle.Air(0, .17f, .74f, .46f, .073f);
            crinkle.Air(.108f, .151f, .82f, .55f, .12f);
            rustle = Bake("Paper", crinkle);
            caughtEnd = Bake("Caught", Motif(.166f, 466.16f, 392, 311.13f, 261.63f));
        }

        void OnDestroy()
        {
            if (output) Destroy(output);
            foreach (var clip in clips) Destroy(clip);
        }

        public void Meow()
        {
            if (Time.unscaledTimeAsDouble < nextMeow) return;
            nextMeow = Time.unscaledTimeAsDouble + .51;
            output.PlayOneShot(meow, .272f);
        }

        public void Jump() => output.PlayOneShot(jump, .145f);
        public void Swipe() => output.PlayOneShot(swipe, .265f);
        public void Fish() => output.PlayOneShot(fish, .28f);

        public void Warning() => output.PlayOneShot(door,.34f);
        public void Alarm() => output.PlayOneShot(alarm,.32f);
        public void Scold() => output.PlayOneShot(scold,.32f);
        public void Rustle() => output.PlayOneShot(rustle,.28f);

        public void Tick()
        {
            if (Time.unscaledTimeAsDouble < nextTick) return;
            nextTick = Time.unscaledTimeAsDouble + .24;
            output.PlayOneShot(tick, .138f);
        }

        public void Finish(bool safe)
        {
            hitPending = broke = false;
            highestCombo = 0;
            output.PlayOneShot(safe ? safeEnd : caughtEnd, .284f);
        }

        // Several contacts often arrive together. Preserve the highest combo and
        // a ceramic break, but play at most one pair of sounds per 85 ms.
        public void Hit(bool fragile, int combo)
        {
            hitPending = true;
            broke |= fragile;
            highestCombo = Mathf.Max(highestCombo, combo);
        }

        void LateUpdate()
        {
            if (!hitPending || Time.unscaledTimeAsDouble < nextHit) return;
            nextHit = Time.unscaledTimeAsDouble + .085;
            output.PlayOneShot(broke ? ceramic : thud, broke ? .242f : .217f);
            if (highestCombo >= 2)
                output.PlayOneShot(accents[Mathf.Min(highestCombo - 2, accents.Length - 1)], .107f);
            hitPending = broke = false;
            highestCombo = 0;
        }

        static Sound Motif(float beat, params float[] notes)
        {
            var s = new Sound(beat * notes.Length + .61f);
            for (int i = 0; i < notes.Length; i++)
            {
                bool last = i == notes.Length - 1;
                s.Note(i * beat, notes[i], last ? .585f : .307f, last ? .55f : .473f);
                if (last || i == 0)
                    s.Note(i * beat, notes[i] * .5f, last ? .652f : .362f, .39f);
            }
            return s;
        }

        static Sound Voice()
        {
            const float length = .531f;
            var s = new Sound(length);
            float phase = 0;
            for (int i = 0; i < s.samples.Length; i++)
            {
                float t = (float)i / Rate, u = t / length;
                float open = Mathf.SmoothStep(0, 1, (u - .078f) / .248f);
                float close = Mathf.SmoothStep(0, 1, (u - .381f) / .593f);
                float hz = 368 + 201 * open - 276 * close + 7 * Mathf.Sin(Tau * 9 * t);
                phase += Tau * hz / Rate;
                float vowel = open * (1 - close);
                float envelope = Mathf.SmoothStep(0, 1, u * 6) * (1 - Mathf.SmoothStep(0, 1, (u - .446f) / .554f));
                s.samples[i] = envelope * (.53f * Mathf.Sin(phase)
                    + (.21f + .185f * vowel) * Mathf.Sin(2 * phase + .32f)
                    + .153f * Mathf.Sin(3 * phase + .8f)
                    + (.039f + .083f * vowel) * Mathf.Sin(4 * phase)
                    + .063f * (1 - close) * Mathf.Sin(5 * phase + 1.7f));
            }
            s.Air(.033f, .456f, .071f, .41f, .125f);
            return s;
        }

        AudioClip Bake(string label, Sound sound)
        {
            float[] samples = sound.samples;
            float peak = .001f;
            foreach (float value in samples) peak = Mathf.Max(peak, Mathf.Abs(value));
            float scale = .78f / peak;
            for (int i = 0; i < samples.Length; i++) samples[i] *= scale;
            var clip = AudioClip.Create(label, samples.Length, 1, Rate, false);
            clip.SetData(samples, 0);
            clips.Add(clip);
            return clip;
        }

        sealed class Sound
        {
            public readonly float[] samples;
            readonly System.Random random = new(1227);
            public Sound(float length) => samples = new float[Mathf.CeilToInt(length * Rate)];

            public void Note(float start, float hz, float length, float volume)
            {
                Glide(start, length, hz, hz, volume, 4.6f / length);
                Glide(start, length, hz * 2.006f, hz * 2.006f, volume * .17f, 7f / length);
                Glide(start, length, hz * 3.02f, hz * 3.02f, volume * .054f, 11f / length);
            }

            public void Glide(float start, float length, float from, float to, float volume, float decay)
            {
                int first = (int)(start * Rate);
                int count = Mathf.Min(samples.Length - first, (int)(length * Rate));
                float phase = 0;
                for (int i = 0; i < count; i++)
                {
                    float t = (float)i / Rate;
                    phase += Tau * Mathf.Lerp(from, to, t / length) / Rate;
                    float fade = Mathf.Min(Mathf.Clamp01(t * 210), Mathf.Clamp01((count - 1 - i) / (Rate * .025f)));
                    samples[first + i] += volume * Mathf.Sin(phase) * fade * Mathf.Exp(-decay * t);
                }
            }

            public void Air(float start, float length, float volume, float fast, float slow)
            {
                int first = (int)(start * Rate);
                int count = Mathf.Min(samples.Length - first, (int)(length * Rate));
                float lo = 0, hi = 0;
                for (int i = 0; i < count; i++)
                {
                    float white = (float)random.NextDouble() * 2 - 1;
                    lo += slow * (white - lo);
                    hi += fast * (white - hi);
                    float fade = Mathf.Sin(Mathf.PI * i / count);
                    samples[first + i] += volume * (hi - lo) * fade * fade;
                }
            }
        }
    }
}

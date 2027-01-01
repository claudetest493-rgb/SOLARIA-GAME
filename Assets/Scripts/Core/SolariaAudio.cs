using UnityEngine;

namespace Solaria.Core
{
    public sealed class SolariaAudio : MonoBehaviour
    {
        private static SolariaAudio instance;
        private AudioSource source;

        public static void PlayCrystal()
        {
            if (instance != null) instance.PlayTone(880f, 0.16f, 0.22f);
        }

        public static void PlayVictory()
        {
            if (instance != null)
            {
                instance.PlayTone(660f, .22f, .2f);
                instance.PlayTone(990f, .42f, .18f, .12f);
            }
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f;
        }

        private void PlayTone(float frequency, float duration, float volume, float delay = 0f)
        {
            AudioClip clip = CreateTone(frequency, duration);
            source.PlayOneShot(clip, volume);
            Destroy(clip, duration + delay + .1f);
        }

        private static AudioClip CreateTone(float frequency, float duration)
        {
            const int sampleRate = 22050;
            int count = Mathf.CeilToInt(sampleRate * duration);
            float[] samples = new float[count];
            for (int i = 0; i < count; i++)
            {
                float t = i / (float)sampleRate;
                float envelope = Mathf.Sin(Mathf.PI * i / count);
                float sweep = frequency * (1f + .12f * t / duration);
                samples[i] = Mathf.Sin(2f * Mathf.PI * sweep * t) * envelope * .35f;
            }
            AudioClip clip = AudioClip.Create("SOLARIA_Chime", count, 1, sampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }
    }
}

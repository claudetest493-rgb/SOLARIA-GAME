using UnityEngine;

namespace Solaria.Core
{
    public sealed class SolariaAudio : MonoBehaviour
    {
        private static SolariaAudio instance;
        private AudioSource source;
        private AudioClip crystalClip;
        private AudioClip victoryLow;
        private AudioClip victoryHigh;
        public static bool Muted { get; private set; }

        public static void ToggleMute()
        {
            Muted = !Muted;
            PlayerPrefs.SetInt("solaria_audio_muted", Muted ? 1 : 0);
            PlayerPrefs.Save();
            if (instance != null) instance.source.mute = Muted;
        }

        public static void PlayCrystal()
        {
            if (instance != null) instance.source.PlayOneShot(instance.crystalClip, .24f);
        }

        public static void PlayVictory()
        {
            if (instance == null) return;
            instance.source.PlayOneShot(instance.victoryLow, .2f);
            instance.source.PlayOneShot(instance.victoryHigh, .16f);
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }
            instance = this;
            Muted = PlayerPrefs.GetInt("solaria_audio_muted", 0) == 1;
            source = gameObject.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.mute = Muted;
            source.spatialBlend = 0f;
            crystalClip = CreateTone(880f, .16f);
            victoryLow = CreateTone(660f, .34f);
            victoryHigh = CreateTone(990f, .42f);
        }

        private void OnDestroy()
        {
            if (instance != this) return;
            instance = null;
            if (crystalClip != null) Destroy(crystalClip);
            if (victoryLow != null) Destroy(victoryLow);
            if (victoryHigh != null) Destroy(victoryHigh);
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

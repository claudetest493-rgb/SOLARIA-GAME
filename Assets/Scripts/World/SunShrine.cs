using UnityEngine;
using Solaria.Core;
using Solaria.UI;

namespace Solaria.World
{
    [RequireComponent(typeof(Collider))]
    public sealed class SunShrine : MonoBehaviour
    {
        private bool completed;
        private void Awake() { GetComponent<Collider>().isTrigger = true; }
        private void Start()
        {
            if (!SolariaProgress.StoryComplete) return;
            completed = true;
            RestoreValleyColors();
            SolariaHUD.SetStoryMessage("The Sun Shrine is awake. The Lost Colors have returned to Solaria!");
        }
        private void OnTriggerEnter(Collider other)
        {
            if (completed || !other.CompareTag("Player")) return;
            if (SolariaProgress.Crystals < SolariaProgress.CrystalsRequired)
            {
                int missing = SolariaProgress.CrystalsRequired - SolariaProgress.Crystals;
                SolariaHUD.SetStoryMessage($"The Sun Shrine is asleep. Find {missing} more Sun Crystal(s).");
                return;
            }
            completed = true;
            SolariaProgress.CompleteStory();
            RestoreValleyColors();
            SolariaAudio.PlayVictory();
            SolariaHUD.SetStoryMessage("The Sun Shrine awakens! Golden light returns to the valley. You restored the Lost Colors of Solaria!");
        }
        private static void RestoreValleyColors()
        {
            RenderSettings.ambientLight = new Color(.86f, .88f, .78f);
            RenderSettings.fogColor = new Color(.82f, .9f, .8f);
            RenderSettings.fogDensity = .0035f;
            Light[] lights = FindObjectsByType<Light>(FindObjectsSortMode.None);
            foreach (Light lightSource in lights)
            {
                if (lightSource.type != LightType.Directional) continue;
                lightSource.color = new Color(1f, .91f, .72f);
                lightSource.intensity = 1.55f;
            }
        }
    }
}
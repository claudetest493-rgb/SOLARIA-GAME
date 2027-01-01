using UnityEngine;
using Solaria.Core;
using Solaria.UI;

namespace Solaria.World
{
    [RequireComponent(typeof(Collider))]
    public sealed class SunShrine : MonoBehaviour
    {
        private bool completed;

        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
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
            SolariaAudio.PlayVictory();
            SolariaHUD.SetStoryMessage("The Sun Shrine awakens! Golden light returns to the valley. You restored the Lost Colors of Solaria!");
        }
    }
}

using UnityEngine;
using Solaria.UI;

namespace Solaria.World
{
    [RequireComponent(typeof(Collider))]
    public sealed class ValleyKeeper : MonoBehaviour
    {
        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            SolariaHUD.SetStoryMessage("The Valley Keeper: The Sun Crystals have scattered. Find all five and restore the colors of Solaria!");
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
                SolariaHUD.SetStoryMessage("Explore the valley and follow the golden crystals.");
        }
    }
}

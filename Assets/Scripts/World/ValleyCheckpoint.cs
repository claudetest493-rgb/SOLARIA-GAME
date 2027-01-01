using UnityEngine;
using Solaria.Player;
using Solaria.UI;

namespace Solaria.World
{
    [RequireComponent(typeof(Collider))]
    public sealed class ValleyCheckpoint : MonoBehaviour
    {
        private void Awake()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            var respawn = other.GetComponent<PlayerRespawn>();
            if (respawn == null) return;

            Vector3 safePosition = new Vector3(transform.position.x, .05f, transform.position.z - 2f);
            respawn.SetCheckpoint(safePosition);
            SolariaHUD.SetStoryMessage("Checkpoint saved. You can return here if you fall.");
        }
    }
}
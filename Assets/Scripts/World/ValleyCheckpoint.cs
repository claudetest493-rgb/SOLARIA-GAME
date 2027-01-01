using UnityEngine;
using Solaria.Player;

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
            if (respawn != null)
                respawn.SetCheckpoint(transform.position + Vector3.back * 2f + Vector3.up * .2f);
        }
    }
}
using UnityEngine;
using Solaria.Core;

namespace Solaria.World
{
    [RequireComponent(typeof(Collider))]
    public sealed class CrystalPickup : MonoBehaviour
    {
        [SerializeField] private float spinSpeed = 85f;
        [SerializeField] private float bobHeight = 0.18f;
        [SerializeField] private float bobSpeed = 2.2f;
        private Vector3 startPosition;
        private bool collected;

        private void Awake()
        {
            startPosition = transform.position;
            GetComponent<Collider>().isTrigger = true;
        }

        private void Update()
        {
            if (collected) return;
            transform.Rotate(Vector3.up, spinSpeed * Time.deltaTime, Space.World);
            Vector3 p = startPosition;
            p.y += Mathf.Sin(Time.time * bobSpeed) * bobHeight;
            transform.position = p;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (collected || !other.CompareTag("Player")) return;
            collected = true;
            SolariaProgress.AddCrystal();
            Destroy(gameObject);
        }
    }
}

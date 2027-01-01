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
        private int crystalIndex = -1;

        public void Initialize(int index)
        {
            crystalIndex = index;
            if (SolariaProgress.IsCrystalCollected(crystalIndex))
            {
                collected = true;
                gameObject.SetActive(false);
            }
        }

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

        private void CreatePickupBurst()
        {
            var burst = new GameObject("Crystal Collection Sparkles");
            burst.transform.position = transform.position;
            var particles = burst.AddComponent<ParticleSystem>();
            var main = particles.main;
            main.duration = .65f;
            main.loop = false;
            main.startLifetime = .55f;
            main.startSpeed = 3.2f;
            main.startSize = .16f;
            main.startColor = new Color(1f, .82f, .28f);
            main.maxParticles = 28;
            var emission = particles.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 22) });
            var shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = .35f;
            Destroy(burst, 1.5f);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (collected || !other.CompareTag("Player")) return;
            if (!SolariaProgress.AddCrystal(crystalIndex)) return;
            collected = true;
            SolariaAudio.PlayCrystal();
            CreatePickupBurst();
            Destroy(gameObject);
        }
    }
}
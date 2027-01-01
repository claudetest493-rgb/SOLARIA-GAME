using UnityEngine;
using Solaria.Core;

namespace Solaria.World
{
    public sealed class ShrineBeacon : MonoBehaviour
    {
        [SerializeField] private float pulseSpeed = 1.6f;
        private Renderer[] rings;
        private Material readyMaterial;
        private Material lockedMaterial;
        private float nextRefresh;

        private void Awake()
        {
            readyMaterial = MakeMaterial(new Color(1f, .78f, .22f), new Color(1f, .55f, .08f) * 2f);
            lockedMaterial = MakeMaterial(new Color(.25f, .65f, .9f), new Color(.08f, .35f, 1f) * 1.4f);
            rings = new Renderer[3];
            for (int i = 0; i < rings.Length; i++)
            {
                var ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                ring.name = "Shrine Beacon Ring";
                ring.transform.SetParent(transform, false);
                ring.transform.localPosition = new Vector3(0f, 7.5f + i * .42f, 0f);
                ring.transform.localScale = new Vector3(1.9f + i * .42f, .035f, 1.9f + i * .42f);
                ring.GetComponent<Collider>().enabled = false;
                rings[i] = ring.GetComponent<Renderer>();
            }
        }

        private void Update()
        {
            float pulse = 1f + Mathf.Sin(Time.time * pulseSpeed) * .08f;
            for (int i = 0; i < rings.Length; i++)
            {
                rings[i].transform.localScale = new Vector3((1.9f + i * .42f) * pulse, .035f, (1.9f + i * .42f) * pulse);
                rings[i].transform.Rotate(Vector3.up, (28f + i * 12f) * Time.deltaTime, Space.Self);
            }

            if (Time.time < nextRefresh) return;
            nextRefresh = Time.time + .5f;
            Material selected = SolariaProgress.Crystals >= SolariaProgress.CrystalsRequired ? readyMaterial : lockedMaterial;
            foreach (var ring in rings) ring.sharedMaterial = selected;
        }

        private static Material MakeMaterial(Color color, Color emission)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader);
            material.color = color;
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor", emission);
            return material;
        }

        private void OnDestroy()
        {
            if (readyMaterial != null) Destroy(readyMaterial);
            if (lockedMaterial != null) Destroy(lockedMaterial);
        }
    }
}
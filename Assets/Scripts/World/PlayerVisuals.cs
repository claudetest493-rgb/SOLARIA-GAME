using UnityEngine;

namespace Solaria.World
{
    public sealed class PlayerVisuals : MonoBehaviour
    {
        private static Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader);
            material.color = color;
            return material;
        }

        private void Start()
        {
            var rootRenderer = GetComponent<Renderer>();
            if (rootRenderer != null) rootRenderer.enabled = false;

            Material skin = MakeMaterial(new Color(1f, .72f, .48f));
            Material coat = MakeMaterial(new Color(.95f, .38f, .12f));
            Material cloth = MakeMaterial(new Color(.15f, .42f, .78f));
            Material dark = MakeMaterial(new Color(.12f, .16f, .22f));
            Material gold = MakeMaterial(new Color(1f, .72f, .16f));

            Part(PrimitiveType.Sphere, "Hero Head", new Vector3(0f, 1.72f, 0f), new Vector3(.58f, .62f, .55f), skin);
            Part(PrimitiveType.Capsule, "Hero Tunic", new Vector3(0f, 1.02f, 0f), new Vector3(.78f, .82f, .55f), coat);
            Part(PrimitiveType.Cube, "Blue Scarf", new Vector3(0f, 1.42f, .28f), new Vector3(.66f, .16f, .16f), cloth);
            Part(PrimitiveType.Cube, "Adventure Backpack", new Vector3(0f, 1.08f, -.34f), new Vector3(.5f, .58f, .25f), dark);
            Part(PrimitiveType.Sphere, "Golden Badge", new Vector3(.23f, 1.12f, .29f), new Vector3(.16f, .16f, .08f), gold);
            Part(PrimitiveType.Capsule, "Left Arm", new Vector3(-.48f, 1.12f, 0f), new Vector3(.22f, .48f, .22f), coat);
            Part(PrimitiveType.Capsule, "Right Arm", new Vector3(.48f, 1.12f, 0f), new Vector3(.22f, .48f, .22f), coat);
            Part(PrimitiveType.Capsule, "Left Boot", new Vector3(-.22f, .22f, .04f), new Vector3(.28f, .42f, .3f), dark);
            Part(PrimitiveType.Capsule, "Right Boot", new Vector3(.22f, .22f, .04f), new Vector3(.28f, .42f, .3f), dark);
        }

        private void Part(PrimitiveType type, string partName, Vector3 localPosition, Vector3 localScale, Material material)
        {
            var part = GameObject.CreatePrimitive(type);
            part.name = partName;
            part.transform.SetParent(transform, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            var collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            part.GetComponent<Renderer>().material = material;
        }
    }
}

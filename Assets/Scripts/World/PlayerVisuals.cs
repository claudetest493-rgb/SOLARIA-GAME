using UnityEngine;

namespace Solaria.World
{
    public sealed class PlayerVisuals : MonoBehaviour
    {
        private Transform body;
        private Transform leftArm;
        private Transform rightArm;
        private Transform leftBoot;
        private Transform rightBoot;
        private Vector3 bodyStart;
        private float walkPhase;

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
            Material eyeWhite = MakeMaterial(new Color(1f, .97f, .88f));

            Part(PrimitiveType.Sphere, "Hero Head", new Vector3(0f, 1.72f, 0f), new Vector3(.58f, .62f, .55f), skin);
            Part(PrimitiveType.Sphere, "Hero Hair", new Vector3(0f, 2.02f, -.015f), new Vector3(.61f, .25f, .57f), dark);
            Part(PrimitiveType.Sphere, "Left Eye White", new Vector3(-.16f, 1.78f, .255f), new Vector3(.14f, .17f, .075f), eyeWhite);
            Part(PrimitiveType.Sphere, "Right Eye White", new Vector3(.16f, 1.78f, .255f), new Vector3(.14f, .17f, .075f), eyeWhite);
            Part(PrimitiveType.Sphere, "Left Pupil", new Vector3(-.145f, 1.77f, .319f), new Vector3(.065f, .09f, .035f), dark);
            Part(PrimitiveType.Sphere, "Right Pupil", new Vector3(.175f, 1.77f, .319f), new Vector3(.065f, .09f, .035f), dark);
            Part(PrimitiveType.Sphere, "Hero Nose", new Vector3(0f, 1.66f, .29f), new Vector3(.09f, .1f, .08f), skin);
            body = Part(PrimitiveType.Capsule, "Hero Tunic", new Vector3(0f, 1.02f, 0f), new Vector3(.78f, .82f, .55f), coat).transform;
            Part(PrimitiveType.Cube, "Blue Scarf", new Vector3(0f, 1.42f, .28f), new Vector3(.66f, .16f, .16f), cloth);
            Part(PrimitiveType.Cube, "Adventure Backpack", new Vector3(0f, 1.08f, -.34f), new Vector3(.5f, .58f, .25f), dark);
            Part(PrimitiveType.Sphere, "Golden Badge", new Vector3(.23f, 1.12f, .29f), new Vector3(.16f, .16f, .08f), gold);
            leftArm = Part(PrimitiveType.Capsule, "Left Arm", new Vector3(-.48f, 1.12f, 0f), new Vector3(.22f, .48f, .22f), coat).transform;
            rightArm = Part(PrimitiveType.Capsule, "Right Arm", new Vector3(.48f, 1.12f, 0f), new Vector3(.22f, .48f, .22f), coat).transform;
            leftBoot = Part(PrimitiveType.Capsule, "Left Boot", new Vector3(-.22f, .22f, .04f), new Vector3(.28f, .42f, .3f), dark).transform;
            rightBoot = Part(PrimitiveType.Capsule, "Right Boot", new Vector3(.22f, .22f, .04f), new Vector3(.28f, .42f, .3f), dark).transform;
            bodyStart = body.localPosition;
        }

        private void Update()
        {
            if (body == null) return;
            var controller = GetComponent<CharacterController>();
            float movement = controller != null ? new Vector3(controller.velocity.x, 0f, controller.velocity.z).magnitude : 0f;
            if (movement > .12f)
                walkPhase += Time.deltaTime * Mathf.Lerp(5f, 11f, movement / 5f);

            float swing = movement > .12f ? Mathf.Sin(walkPhase) * .55f : 0f;
            leftArm.localRotation = Quaternion.Euler(swing * Mathf.Rad2Deg, 0f, 0f);
            rightArm.localRotation = Quaternion.Euler(-swing * Mathf.Rad2Deg, 0f, 0f);
            leftBoot.localRotation = Quaternion.Euler(-swing * Mathf.Rad2Deg, 0f, 0f);
            rightBoot.localRotation = Quaternion.Euler(swing * Mathf.Rad2Deg, 0f, 0f);
            body.localPosition = bodyStart + Vector3.up * (movement > .12f ? Mathf.Abs(Mathf.Sin(walkPhase * 2f)) * .045f : 0f);
        }

        private GameObject Part(PrimitiveType type, string partName, Vector3 localPosition, Vector3 localScale, Material material)
        {
            var part = GameObject.CreatePrimitive(type);
            part.name = partName;
            part.transform.SetParent(transform, false);
            part.transform.localPosition = localPosition;
            part.transform.localScale = localScale;
            var collider = part.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
            part.GetComponent<Renderer>().material = material;
            return part;
        }
    }
}

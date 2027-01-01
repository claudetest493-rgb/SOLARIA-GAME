using UnityEngine;
using Solaria.CameraSystem;
using Solaria.Player;
using Solaria.UI;
using Solaria.World;

namespace Solaria.Core
{
    public static class SolariaBootstrap
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void CreateOpeningLevel()
        {
            if (Object.FindFirstObjectByType<SolariaBootstrapMarker>() != null) return;

            var marker = new GameObject("SOLARIA_RuntimeWorld");
            marker.AddComponent<SolariaBootstrapMarker>();
            SolariaProgress.Load();
            new GameObject("SOLARIA_Performance").AddComponent<FrameRateSettings>();
            new GameObject("SOLARIA_Audio").AddComponent<SolariaAudio>();
            new GameObject("SOLARIA_PauseMenu").AddComponent<SolariaPauseMenu>();
            new GameObject("SOLARIA_TitleScreen").AddComponent<SolariaTitleScreen>();
            BuildWorld();
        }

        private static void BuildWorld()
        {
            RenderSettings.ambientLight = new Color(.62f, .68f, .78f);
            RenderSettings.fog = true;
            RenderSettings.fogColor = new Color(.68f, .82f, .88f);
            RenderSettings.fogDensity = .006f;

            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Meadow";
            ground.transform.localScale = new Vector3(12f, 1f, 12f);
            ground.GetComponent<Renderer>().material = Material(new Color(.27f, .62f, .31f));

            CreatePlayer();
            CreateScenery();
            CreatePathAndPond();
            CreateCrystals();
            CreateValleyKeeper();
            CreateLoreStones();
            CreateSunShrine();
            CreateFireflies();

            var hud = new GameObject("SOLARIA_HUD");
            hud.AddComponent<SolariaHUD>();

            var lightObject = new GameObject("Warm Sun");
            var sun = lightObject.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.25f;
            lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        }

        private static void CreatePlayer()
        {
            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "Player - Sol";
            player.tag = "Player";
            player.transform.position = new Vector3(0f, .05f, -7f);
            player.transform.localScale = new Vector3(.8f, 1.15f, .8f);
            player.GetComponent<Renderer>().material = Material(new Color(1f, .58f, .19f));
            Object.Destroy(player.GetComponent<CapsuleCollider>());
            var controller = player.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = .42f;
            controller.center = new Vector3(0f, 1f, 0f);
            var playerController = player.AddComponent<ThirdPersonController>();
            player.AddComponent<PlayerRespawn>();
            player.AddComponent<PlayerVisuals>();

            var cameraObject = Camera.main != null ? Camera.main.gameObject : new GameObject("Main Camera");
            cameraObject.tag = "MainCamera";
            cameraObject.transform.position = player.transform.position + new Vector3(0f, 3f, -5f);
            var camera = cameraObject.GetComponent<Camera>();
            if (camera == null) camera = cameraObject.AddComponent<Camera>();
            camera.fieldOfView = 62f;
            var follow = cameraObject.GetComponent<ThirdPersonCameraFollow>();
            if (follow == null) follow = cameraObject.AddComponent<ThirdPersonCameraFollow>();
            follow.SetTarget(player.transform);
            if (Application.isMobilePlatform)
            {
                var touchObject = new GameObject("SOLARIA_MobileControls");
                touchObject.AddComponent<MobileTouchControls>().Initialize(playerController, follow);
            }
        }

        private static void CreateScenery()
        {
            Material trunkMaterial = Material(new Color(.38f, .22f, .12f));
            Material crownMaterial = Material(new Color(.16f, .48f, .25f));
            for (int i = 0; i < 34; i++)
            {
                float angle = i * 2.39996f;
                float radius = 12f + (i % 5) * 2.2f;
                Vector3 p = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
                var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.name = "Cartoon Tree Trunk";
                trunk.transform.position = p + Vector3.up * 1.2f;
                trunk.transform.localScale = new Vector3(.48f, 1.2f, .48f);
                trunk.GetComponent<Renderer>().sharedMaterial = trunkMaterial;

                var crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.name = "Tree Canopy";
                crown.transform.position = p + Vector3.up * 3f;
                crown.transform.localScale = new Vector3(2.8f, 2.3f, 2.8f);
                crown.GetComponent<Renderer>().sharedMaterial = crownMaterial;
            }

            CreateLandmark(new Vector3(0f, 1.5f, 15f), new Vector3(5f, 3f, 2f), new Color(.42f, .58f, .82f), "Old Color Shrine");
            CreateLandmark(new Vector3(-15f, 1f, 3f), new Vector3(3f, 2f, 3f), new Color(.88f, .68f, .25f), "Golden Arch");
        }

        private static void CreateLandmark(Vector3 position, Vector3 scale, Color color, string objectName)
        {
            var landmark = GameObject.CreatePrimitive(PrimitiveType.Cube);
            landmark.name = objectName;
            landmark.transform.position = position;
            landmark.transform.localScale = scale;
            landmark.GetComponent<Renderer>().material = Material(color);
        }


        private static void CreateValleyKeeper()
        {
            var keeper = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            keeper.name = "The Valley Keeper";
            keeper.transform.position = new Vector3(0f, 1.1f, 12f);
            keeper.transform.localScale = new Vector3(.9f, 1.4f, .9f);
            keeper.GetComponent<Renderer>().material = Material(new Color(.28f, .72f, .82f));
            Object.Destroy(keeper.GetComponent<CapsuleCollider>());
            var trigger = keeper.AddComponent<SphereCollider>();
            trigger.isTrigger = true;
            trigger.radius = 3.5f;
            keeper.AddComponent<ValleyKeeper>();
            keeper.AddComponent<ValleyCheckpoint>();

            var keeperHead = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            keeperHead.name = "Keeper Face";
            keeperHead.transform.SetParent(keeper.transform, false);
            keeperHead.transform.localPosition = new Vector3(0f, .78f, .08f);
            keeperHead.transform.localScale = new Vector3(.62f, .62f, .58f);
            keeperHead.GetComponent<Renderer>().material = Material(new Color(.98f, .78f, .56f));
            Object.Destroy(keeperHead.GetComponent<Collider>());

            var keeperHat = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            keeperHat.name = "Keeper Leaf Hat";
            keeperHat.transform.SetParent(keeper.transform, false);
            keeperHat.transform.localPosition = new Vector3(0f, 1.18f, .02f);
            keeperHat.transform.localScale = new Vector3(.58f, .12f, .58f);
            keeperHat.GetComponent<Renderer>().material = Material(new Color(.22f, .48f, .25f));
            Object.Destroy(keeperHat.GetComponent<Collider>());

            var staff = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            staff.name = "Keeper Wooden Staff";
            staff.transform.SetParent(keeper.transform, false);
            staff.transform.localPosition = new Vector3(.72f, -.1f, .05f);
            staff.transform.localRotation = Quaternion.Euler(0f, 0f, -8f);
            staff.transform.localScale = new Vector3(.09f, 1.05f, .09f);
            staff.GetComponent<Renderer>().material = Material(new Color(.38f, .23f, .12f));
            Object.Destroy(staff.GetComponent<Collider>());

            var staffGem = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            staffGem.name = "Keeper Staff Gem";
            staffGem.transform.SetParent(staff.transform, false);
            staffGem.transform.localPosition = new Vector3(0f, .95f, 0f);
            staffGem.transform.localScale = Vector3.one * .35f;
            var gemMaterial = Material(new Color(.35f, .85f, 1f));
            gemMaterial.EnableKeyword("_EMISSION");
            gemMaterial.SetColor("_EmissionColor", new Color(.1f, .7f, 1f) * 1.5f);
            staffGem.GetComponent<Renderer>().material = gemMaterial;
            Object.Destroy(staffGem.GetComponent<Collider>());
        }


        private static void CreateLoreStones()
        {
            Vector3[] positions = { new Vector3(-4f, .7f, 5f), new Vector3(8f, .7f, 12f), new Vector3(-7f, .7f, 22f) };
            string[] titles = { "The First Dawn", "The River's Promise", "The Keeper's Oath" };
            string[] messages =
            {
                "When the first sunrise touched this valley, every color was born from a single spark of hope.",
                "The river carries old songs. It remembers every traveler who crossed these meadows with a kind heart.",
                "I will guard the Sun Shrine until the five lost lights return. No darkness lasts forever."
            };
            Material stoneMaterial = Material(new Color(.42f, .48f, .57f));
            for (int i = 0; i < positions.Length; i++)
            {
                var stone = GameObject.CreatePrimitive(PrimitiveType.Cube);
                stone.name = "Ancient Lore Stone " + (i + 1);
                stone.transform.position = positions[i];
                stone.transform.localScale = new Vector3(.85f, 1.35f, .32f);
                stone.transform.rotation = Quaternion.Euler(0f, i * 67f, 0f);
                stone.GetComponent<Renderer>().sharedMaterial = stoneMaterial;
                stone.GetComponent<Collider>().enabled = false;
                var trigger = stone.AddComponent<SphereCollider>();
                trigger.radius = 2.2f; trigger.isTrigger = true;
                stone.AddComponent<LoreStone>().Initialize(i, titles[i], messages[i]);
            }
        }

        private static void CreateSunShrine()
        {
            Vector3 center = new Vector3(0f, 0f, 28f);
            CreateLandmark(center + Vector3.up * .35f, new Vector3(7f, .7f, 5f), new Color(.78f, .68f, .42f), "Sun Shrine Platform");
            CreateLandmark(center + new Vector3(-2.5f, 2.5f, 0f), new Vector3(.8f, 5f, .8f), new Color(.86f, .72f, .38f), "Shrine Left Pillar");
            CreateLandmark(center + new Vector3(2.5f, 2.5f, 0f), new Vector3(.8f, 5f, .8f), new Color(.86f, .72f, .38f), "Shrine Right Pillar");
            CreateLandmark(center + new Vector3(0f, 5f, 0f), new Vector3(5.8f, .8f, .8f), new Color(1f, .82f, .36f), "Shrine Golden Lintel");

            var triggerObject = new GameObject("Sun Shrine Story Trigger");
            triggerObject.transform.position = center + Vector3.up * 1.5f;
            var trigger = triggerObject.AddComponent<BoxCollider>();
            trigger.isTrigger = true;
            trigger.size = new Vector3(6f, 4f, 5f);
            triggerObject.AddComponent<SunShrine>();
            triggerObject.AddComponent<ShrineBeacon>();
            var player = GameObject.FindGameObjectWithTag("Player");
            SolariaHUD.SetQuestTargets(player != null ? player.transform : null, triggerObject.transform);

            var glowObject = new GameObject("Shrine Warm Glow");
            glowObject.transform.position = center + Vector3.up * 3f;
            var glow = glowObject.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.color = new Color(1f, .72f, .28f);
            glow.range = 12f;
            glow.intensity = .9f;
        }

        private static void CreateFireflies()
        {
            var fireflyMaterial = Material(new Color(1f, .9f, .38f));
            fireflyMaterial.EnableKeyword("_EMISSION");
            fireflyMaterial.SetColor("_EmissionColor", new Color(1f, .72f, .2f) * 1.8f);
            for (int i = 0; i < 18; i++)
            {
                var orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                orb.name = "Valley Firefly";
                orb.transform.position = new Vector3(
                    Random.Range(-22f, 22f),
                    Random.Range(1.2f, 4.5f),
                    Random.Range(-8f, 30f));
                orb.transform.localScale = Vector3.one * .13f;
                orb.GetComponent<Renderer>().sharedMaterial = fireflyMaterial;
                Object.Destroy(orb.GetComponent<Collider>());
                orb.AddComponent<Firefly>();
            }
        }


        private static void CreatePathAndPond()
        {
            Material pathMaterial = Material(new Color(.72f, .62f, .43f));
            for (int i = 0; i < 13; i++)
            {
                var stone = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                stone.name = "Winding Path Stone";
                stone.transform.position = new Vector3(Mathf.Sin(i * .42f) * 1.7f, .035f, -4f + i * 2.35f);
                stone.transform.localScale = new Vector3(1.7f, .07f, 1.15f);
                stone.transform.rotation = Quaternion.Euler(0f, Mathf.Sin(i * .7f) * 13f, 0f);
                stone.GetComponent<Renderer>().material = pathMaterial;
            }

            var pond = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pond.name = "Little Blue Pond";
            pond.transform.position = new Vector3(12f, .02f, 17f);
            pond.transform.localScale = new Vector3(8f, .08f, 5f);
            var water = Material(new Color(.12f, .58f, .78f, .82f));
            water.SetFloat("_Metallic", .18f);
            pond.GetComponent<Renderer>().material = water;

            Material pinkFlower = Material(new Color(1f, .55f, .72f));
            Material goldFlower = Material(new Color(1f, .83f, .28f));
            for (int i = 0; i < 22; i++)
            {
                float angle = i * Mathf.PI * 2f / 22f;
                Vector3 position = new Vector3(12f + Mathf.Cos(angle) * 4.5f, .35f, 17f + Mathf.Sin(angle) * 3f);
                var flower = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                flower.name = "Pondside Wildflower";
                flower.transform.position = position;
                flower.transform.localScale = new Vector3(.22f, .34f, .22f);
                flower.GetComponent<Renderer>().sharedMaterial = i % 2 == 0 ? pinkFlower : goldFlower;
            }

            Material rockMaterial = Material(new Color(.42f, .48f, .5f));
            for (int i = 0; i < 10; i++)
            {
                var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                rock.name = "Meadow Rock";
                rock.transform.position = new Vector3(Random.Range(-18f, 18f), .28f, Random.Range(-2f, 30f));
                rock.transform.localScale = new Vector3(Random.Range(.5f, 1.1f), Random.Range(.35f, .7f), Random.Range(.5f, 1f));
                rock.GetComponent<Renderer>().sharedMaterial = rockMaterial;
            }
        }

        private static void CreateCrystals()
        {
            Vector3[] points =
            {
                new Vector3(5f, 1.1f, -3f), new Vector3(-5f, 1.1f, -1f),
                new Vector3(7f, 1.1f, 9f), new Vector3(-8f, 1.1f, 11f),
                new Vector3(1f, 1.1f, 19f)
            };

            var crystalMaterial = Material(new Color(1f, .78f, .18f));
            crystalMaterial.EnableKeyword("_EMISSION");
            crystalMaterial.SetColor("_EmissionColor", new Color(1f, .55f, .08f) * 1.4f);
            for (int i = 0; i < points.Length; i++)
            {
                var crystal = GameObject.CreatePrimitive(PrimitiveType.Cube);
                crystal.name = "Sun Crystal " + (i + 1);
                crystal.transform.position = points[i];
                crystal.transform.localScale = new Vector3(.8f, 1.5f, .8f);
                crystal.transform.rotation = Quaternion.Euler(0f, 45f, 45f);
                crystal.GetComponent<Renderer>().sharedMaterial = crystalMaterial;
                var collider = crystal.GetComponent<Collider>();
                collider.isTrigger = true;
                var pickup = crystal.AddComponent<CrystalPickup>();
                pickup.Initialize(i);
            }
        }

        private static Material Material(Color color)
        {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader);
            material.color = color;
            return material;
        }
    }

    public sealed class SolariaBootstrapMarker : MonoBehaviour { }
}

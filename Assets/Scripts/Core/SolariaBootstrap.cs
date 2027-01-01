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
            CreateCrystals();
            CreateValleyKeeper();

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
            player.transform.position = new Vector3(0f, 1.2f, -7f);
            player.transform.localScale = new Vector3(.8f, 1.15f, .8f);
            player.GetComponent<Renderer>().material = Material(new Color(1f, .58f, .19f));
            Object.Destroy(player.GetComponent<CapsuleCollider>());
            var controller = player.AddComponent<CharacterController>();
            controller.height = 2f;
            controller.radius = .42f;
            controller.center = new Vector3(0f, 1f, 0f);
            var playerController = player.AddComponent<ThirdPersonController>();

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
            for (int i = 0; i < 34; i++)
            {
                float angle = i * 2.39996f;
                float radius = 12f + (i % 5) * 2.2f;
                Vector3 p = new Vector3(Mathf.Cos(angle) * radius, 0f, Mathf.Sin(angle) * radius);
                var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                trunk.name = "Cartoon Tree Trunk";
                trunk.transform.position = p + Vector3.up * 1.2f;
                trunk.transform.localScale = new Vector3(.48f, 1.2f, .48f);
                trunk.GetComponent<Renderer>().material = Material(new Color(.38f, .22f, .12f));

                var crown = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                crown.name = "Tree Canopy";
                crown.transform.position = p + Vector3.up * 3f;
                crown.transform.localScale = new Vector3(2.8f, 2.3f, 2.8f);
                crown.GetComponent<Renderer>().material = Material(new Color(.16f, .48f, .25f));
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
        }

        private static void CreateCrystals()
        {
            Vector3[] points =
            {
                new Vector3(5f, 1.1f, -3f), new Vector3(-5f, 1.1f, -1f),
                new Vector3(7f, 1.1f, 9f), new Vector3(-8f, 1.1f, 11f),
                new Vector3(1f, 1.1f, 19f)
            };

            for (int i = 0; i < points.Length; i++)
            {
                var crystal = GameObject.CreatePrimitive(PrimitiveType.Cube);
                crystal.name = "Sun Crystal " + (i + 1);
                crystal.transform.position = points[i];
                crystal.transform.localScale = new Vector3(.8f, 1.5f, .8f);
                crystal.transform.rotation = Quaternion.Euler(0f, 45f, 45f);
                crystal.GetComponent<Renderer>().material = Material(new Color(1f, .78f, .18f));
                var collider = crystal.GetComponent<Collider>();
                collider.isTrigger = true;
                crystal.AddComponent<CrystalPickup>();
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

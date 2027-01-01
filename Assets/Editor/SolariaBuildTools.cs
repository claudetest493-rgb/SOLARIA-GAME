#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Solaria.EditorTools
{
    public static class SolariaBuildTools
    {
        private const string ScenePath = "Assets/Scenes/SolariaOpening.unity";

        [InitializeOnLoadMethod]
        private static void PrepareProject()
        {
            EditorApplication.delayCall += EnsureScene;
        }

        private static void EnsureScene()
        {
            if (!File.Exists(ScenePath))
            {
                Directory.CreateDirectory("Assets/Scenes");
                var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                scene.name = "SolariaOpening";
                EditorSceneManager.SaveScene(scene, ScenePath);
            }
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        [MenuItem("SOLARIA/1 - Create or Refresh Opening Scene")]
        public static void CreateOpeningScene()
        {
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            scene.name = "SolariaOpening";
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            Debug.Log("SOLARIA opening scene created. Runtime bootstrap builds the first playable valley.");
        }

        [MenuItem("SOLARIA/2 - Build Windows 64-bit")]
        public static void BuildWindows()
        {
            EnsureScene();
            Directory.CreateDirectory("Builds/Windows");
            var options = new BuildPlayerOptions {
                scenes = new[] { ScenePath },
                locationPathName = "Builds/Windows/SOLARIA.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            Report(BuildPipeline.BuildPlayer(options));
        }

        [MenuItem("SOLARIA/3 - Build Android APK")]
        public static void BuildAndroid()
        {
            EnsureScene();
            EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.solaria.cartoonadventure");
            PlayerSettings.productName = "SOLARIA";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            PlayerSettings.companyName = "SOLARIA Studio";
            PlayerSettings.bundleVersion = "0.1.0";
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            Directory.CreateDirectory("Builds/Android");
            var options = new BuildPlayerOptions {
                scenes = new[] { ScenePath },
                locationPathName = "Builds/Android/SOLARIA.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            Report(BuildPipeline.BuildPlayer(options));
        }

        private static void EnsureScene()
        {
            if (!File.Exists(ScenePath)) CreateOpeningScene();
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }

        private static void Report(BuildReport report)
        {
            if (report.summary.result == BuildResult.Succeeded)
                Debug.Log($"SOLARIA build succeeded: {report.summary.outputPath} ({report.summary.totalSize} bytes)");
            else
                Debug.LogError($"SOLARIA build failed: {report.summary.result} — {report.summary.totalErrors} errors");
        }
    }
}
#endif

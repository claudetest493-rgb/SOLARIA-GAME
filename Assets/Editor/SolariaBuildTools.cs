#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Solaria.EditorTools
{
    public static class SolariaBuildTools
    {
        private const string ScenePath = "Assets/Scenes/SolariaOpening.unity";
        private static BuildReport lastBuildReport;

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
                AssetDatabase.Refresh();
            }

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
        }

        private static void ConfigureCommonSettings()
        {
            PlayerSettings.productName = "SOLARIA";
            PlayerSettings.companyName = "SOLARIA Studio";
            PlayerSettings.bundleVersion = "1.0.0";
        }

        [MenuItem("SOLARIA/1 - Create or Refresh Opening Scene")]
        public static void CreateOpeningScene()
        {
            Directory.CreateDirectory("Assets/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            scene.name = "SolariaOpening";
            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("SOLARIA opening scene created. Runtime bootstrap builds the first playable valley.");
        }

        [MenuItem("SOLARIA/2 - Build Windows 64-bit")]
        public static void BuildWindows()
        {
            EnsureScene();
            ConfigureCommonSettings();
            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64))
            {
                Debug.LogError("Could not switch Unity to Windows 64-bit build target.");
                lastBuildReport = null;
                return;
            }

            Directory.CreateDirectory("Builds/Windows");
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = "Builds/Windows/SOLARIA.exe",
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            };
            lastBuildReport = BuildPipeline.BuildPlayer(options);
            Report(lastBuildReport);
        }

        [MenuItem("SOLARIA/3 - Build Android APK")]
        public static void BuildAndroid()
        {
            EnsureScene();
            ConfigureCommonSettings();
            if (!EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android))
            {
                Debug.LogError("Could not switch Unity to Android build target. Install the Android Build Support module.");
                lastBuildReport = null;
                return;
            }

            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.solaria.cartoonadventure");
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            EditorUserBuildSettings.buildAppBundle = false;
            Directory.CreateDirectory("Builds/Android");
            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = "Builds/Android/SOLARIA.apk",
                target = BuildTarget.Android,
                options = BuildOptions.None
            };
            lastBuildReport = BuildPipeline.BuildPlayer(options);
            Report(lastBuildReport);
        }

        // GameCI invokes these entry points and uses the Unity exit code as the build result.
        public static void BuildWindowsForCI()
        {
            BuildWindows();
            EditorApplication.Exit(lastBuildReport != null && lastBuildReport.summary.result == BuildResult.Succeeded ? 0 : 1);
        }

        public static void BuildAndroidForCI()
        {
            BuildAndroid();
            EditorApplication.Exit(lastBuildReport != null && lastBuildReport.summary.result == BuildResult.Succeeded ? 0 : 1);
        }

        private static void Report(BuildReport report)
        {
            if (report != null && report.summary.result == BuildResult.Succeeded)
                Debug.Log($"SOLARIA build succeeded: {report.summary.outputPath} ({report.summary.totalSize} bytes)");
            else if (report != null)
                Debug.LogError($"SOLARIA build failed: {report.summary.result} — {report.summary.totalErrors} errors");
        }
    }
}
#endif

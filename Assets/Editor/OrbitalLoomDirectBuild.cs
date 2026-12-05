using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace OrbitalLoom.Editor
{
    public static class OrbitalLoomDirectBuild
    {
        public static void Export()
        {
            string destination = Environment.GetEnvironmentVariable("ORBITAL_LOOM_EXPORT_DIR");
            if (string.IsNullOrWhiteSpace(destination)) destination = Path.GetFullPath("Builds/AndroidExport-1.0.0");
            if (Directory.Exists(destination) && Directory.EnumerateFileSystemEntries(destination).Any())
                throw new InvalidOperationException("Export destination must be empty: " + destination);
            EditorSceneManager.OpenScene(OrbitalLoomProjectTools.ScenePath);
            OrbitalLoomProjectTools.Validate();
            PlayerSettings.bundleVersion = "1.0.0";
            PlayerSettings.Android.bundleVersionCode = 29;
            PlayerSettings.Android.targetSdkVersion = AndroidSdkVersions.AndroidApiLevel36;
            EditorUserBuildSettings.exportAsGoogleAndroidProject = true;
            EditorUserBuildSettings.development = false;
            EditorUserBuildSettings.buildAppBundle = false;
            EditorUserBuildSettings.androidCreateSymbols = AndroidCreateSymbols.Disabled;
            ConfigureAndroidApplicationIcon();
            AssetDatabase.SaveAssets();
            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions {
                scenes = scenes, locationPathName = destination, target = BuildTarget.Android, options = BuildOptions.None
            });
            string sceneAsset = Path.Combine(destination, "unityLibrary", "src", "main", "assets",
                "SpatialAdapterExport", "Assets", "Scenes", "OrbitalLoom.unity.glb");
            bool sceneAssetReady = File.Exists(sceneAsset) && new FileInfo(sceneAsset).Length > 0;
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Brand/OrbitalLoomIcon.png");
            int launcherIconFileCount = 0;
            bool applicationIconReady = icon != null && ApplyLauncherIcons(destination, icon, out launcherIconFileCount);
            File.WriteAllText("Builds/Direct-Export.txt", report.summary.result + "\nErrors=" + report.summary.totalErrors
                + "\nWarnings=" + report.summary.totalWarnings + "\nDuration=" + report.summary.totalTime
                + "\nSpatialAdapterSceneAsset=" + sceneAssetReady + "\nSceneAssetBytes="
                + (sceneAssetReady ? new FileInfo(sceneAsset).Length.ToString() : "0")
                + "\nAndroidApplicationIcon=" + applicationIconReady
                + "\nAndroidLauncherIconFiles=" + launcherIconFileCount);
            Debug.Log("[Orbital Loom] DIRECT_EXPORT " + report.summary.result);
            int code = report.summary.result == BuildResult.Succeeded && sceneAssetReady && applicationIconReady ? 0 : 1;
            if (!sceneAssetReady) Debug.LogError("[Orbital Loom] SpatialAdapter scene GLB is missing from the exported Gradle project: " + sceneAsset);
            if (!applicationIconReady) Debug.LogError("[Orbital Loom] Android platform launcher icon slots do not all use the Orbital Loom icon.");
            EditorApplication.delayCall += () => EditorApplication.Exit(code);
        }

        public static void ConfigureAndroidApplicationIcon()
        {
            var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Brand/OrbitalLoomIcon.png");
            if (icon == null) throw new InvalidOperationException("Orbital Loom application icon asset is missing.");
            foreach (IconKind kind in new[] { IconKind.Any, IconKind.Application })
            {
                int[] sizes = PlayerSettings.GetIconSizesForTargetGroup(BuildTargetGroup.Android, kind);
                if (sizes == null || sizes.Length == 0)
                    throw new InvalidOperationException("Android icon slots are unavailable for " + kind + ".");
                PlayerSettings.SetIconsForTargetGroup(BuildTargetGroup.Android,
                    Enumerable.Repeat(icon, sizes.Length).ToArray(), kind);
            }

            var getKinds = typeof(PlayerSettings).GetMethod("GetSupportedIconKindsForPlatform",
                BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic, null,
                new[] { typeof(BuildTargetGroup) }, null);
            if (getKinds == null)
                throw new InvalidOperationException("Unity did not expose Android platform icon kinds.");
            var platformKinds = (PlatformIconKind[])getKinds.Invoke(null, new object[] { BuildTargetGroup.Android });
            if (platformKinds == null || platformKinds.Length == 0)
                throw new InvalidOperationException("Unity returned no Android platform icon kinds.");

            foreach (var kind in platformKinds)
            {
                var slots = PlayerSettings.GetPlatformIcons(BuildTargetGroup.Android, kind);
                if (slots == null || slots.Length == 0)
                    throw new InvalidOperationException("Android platform icon slots are unavailable for " + kind + ".");
                foreach (var slot in slots)
                {
                    if (slot.maxLayerCount <= 0)
                        throw new InvalidOperationException("Android icon slot has no layers for " + kind + ".");
                    slot.SetTextures(Enumerable.Repeat(icon, slot.maxLayerCount).ToArray());
                }
                PlayerSettings.SetPlatformIcons(BuildTargetGroup.Android, kind, slots);
                Debug.Log("[Orbital Loom] Android platform icons assigned: " + kind + ", slots=" + slots.Length);
            }
        }

        private static bool ApplyLauncherIcons(string destination, Texture2D icon, out int updatedFiles)
        {
            updatedFiles = 0;
            string resourceRoot = Path.Combine(destination, "launcher", "src", "main", "res");
            if (icon == null || !Directory.Exists(resourceRoot)) return false;

            string[] appIcons = Directory.GetFiles(resourceRoot, "app_icon.png", SearchOption.AllDirectories);
            string[] adaptiveForegrounds = Directory.GetFiles(resourceRoot, "ic_launcher_foreground.png", SearchOption.AllDirectories);
            if (appIcons.Length == 0 || adaptiveForegrounds.Length == 0) return false;

            string sourcePath = Path.GetFullPath(AssetDatabase.GetAssetPath(icon));
            byte[] iconBytes = File.ReadAllBytes(sourcePath);
            string[] launcherIcons = appIcons.Concat(adaptiveForegrounds).Distinct().ToArray();
            foreach (string launcherIcon in launcherIcons)
                File.WriteAllBytes(launcherIcon, iconBytes);

            updatedFiles = launcherIcons.Length;
            return launcherIcons.All(path => File.ReadAllBytes(path).SequenceEqual(iconBytes));
        }
    }
}

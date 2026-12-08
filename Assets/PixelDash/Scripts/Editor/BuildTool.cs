using System.Linq;
using TypedAddressables.Editor;
using UnityEditor;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace PixelDash.Editor
{
    /// <summary>
    /// Builds the Windows player: applies the SmartAddresser rules, validates the asset keys, builds the
    /// Addressables content, then the player.
    /// </summary>
    public static class BuildTool
    {
        public const string OutputPath = "Builds/Windows/PixelDash.exe";

        [MenuItem("Tools/PixelDash/Build Windows")]
        public static void BuildWindows()
        {
            Build();
        }

        /// <summary>Entry point for <c>-batchmode -executeMethod</c>: exits with code 1 when the build fails.</summary>
        public static void BuildWindowsAndExit()
        {
            EditorApplication.Exit(Build() ? 0 : 1);
        }

        private static bool Build()
        {
            // Validate before the content build, which would otherwise build unchecked addresses.
            AddressableLayout.ApplyRules();
            if (!AssetPathValidationMenu.ValidateAndLog())
                return false;

            AddressableAssetSettings.BuildPlayerContent(out var content);
            if (!string.IsNullOrEmpty(content.Error))
            {
                Debug.LogError($"[PixelDash] Addressables content build failed: {content.Error}");
                return false;
            }

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                locationPathName = OutputPath,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None,
            });

            var summary = report.summary;
            if (summary.result != BuildResult.Succeeded)
            {
                Debug.LogError($"[PixelDash] Player build {summary.result} with {summary.totalErrors} errors.");
                return false;
            }

            Debug.Log($"[PixelDash] Built {OutputPath} ({summary.totalSize / (1024 * 1024)} MB) in {summary.totalTime.TotalSeconds:0}s.");
            return true;
        }
    }
}

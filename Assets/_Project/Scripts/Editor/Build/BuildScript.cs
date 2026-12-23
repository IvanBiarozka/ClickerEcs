using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace ClickToEarn.Build
{
    /// <summary>
    /// Player builds from the menu or the command line
    /// (<c>-executeMethod ClickToEarn.Build.BuildScript.BuildDevelopmentMac</c>).
    /// Uses the scenes from Build Settings; output goes to the git-ignored Builds/ folder.
    /// </summary>
    public static class BuildScript
    {
        private const string DevelopmentMacPath = "Builds/DevelopmentMac/ClickToEarn.app";

        [MenuItem("Tools/Build/Development (macOS)")]
        public static void BuildDevelopmentMac()
        {
            BuildPlayerOptions options = new BuildPlayerOptions
            {
                scenes = EditorBuildSettingsScene.GetActiveSceneList(EditorBuildSettings.scenes),
                locationPathName = DevelopmentMacPath,
                target = BuildTarget.StandaloneOSX,
                options = BuildOptions.Development
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            Debug.Log($"[BuildScript] {report.summary.result}: {report.summary.outputPath}");

            if (Application.isBatchMode)
                EditorApplication.Exit(report.summary.result == BuildResult.Succeeded ? 0 : 1);
        }
    }
}

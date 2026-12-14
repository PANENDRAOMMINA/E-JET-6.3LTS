using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Command-line / menu build for Android.
// Menu: Build > Android Development APK
// CLI:  Unity.exe -batchmode -quit -projectPath <path> -buildTarget Android -executeMethod AndroidBuilder.BuildDevelopment
public static class AndroidBuilder
{
    const string OutputPath = "Builds/Android/E-JET-dev.apk";

    [MenuItem("Build/Android Development APK")]
    public static void BuildDevelopment()
    {
        // Use the scenes ticked in the Build Profile scene list.
        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        EditorUserBuildSettings.buildAppBundle = false; // APK, so it can be installed directly

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = OutputPath,
            target = BuildTarget.Android,
            targetGroup = BuildTargetGroup.Android,
            options = BuildOptions.Development | BuildOptions.ConnectWithProfiler
        };

        // Development builds are signed with Unity's debug key, so no keystore password is needed.
        // Your release keystore setting is restored right after the build.
        bool usedCustomKeystore = PlayerSettings.Android.useCustomKeystore;
        PlayerSettings.Android.useCustomKeystore = false;

        BuildReport report;
        try
        {
            report = BuildPipeline.BuildPlayer(options);
        }
        finally
        {
            PlayerSettings.Android.useCustomKeystore = usedCustomKeystore;
            AssetDatabase.SaveAssets();
        }
        BuildSummary summary = report.summary;
        Debug.Log($"[AndroidBuilder] Result: {summary.result}, size: {summary.totalSize / (1024f * 1024f):F1} MB, " +
                  $"errors: {summary.totalErrors}, output: {OutputPath}");

        if (Application.isBatchMode)
            EditorApplication.Exit(summary.result == BuildResult.Succeeded ? 0 : 1);
    }
}

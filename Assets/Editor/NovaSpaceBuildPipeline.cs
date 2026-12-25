using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace NovaSpace.Editor
{
    /// <summary>
    /// CI/CD & local Android APK build entry point for NovaSpace.
    /// </summary>
    public static class NovaSpaceBuildPipeline
    {
        private const string ScenePath = "Assets/NovaSpace/Scenes/NovaSpaceMain.unity";

        [MenuItem("NovaSpace/Build Android APK")]
        public static void BuildAndroidApkLocal()
        {
            PerformAndroidBuildInternal("Builds/Android/NovaSpace.apk");
        }

        /// <summary>
        /// Entry point invoked by GameCI unity-builder (`buildMethod`).
        /// </summary>
        public static void PerformAndroidBuild()
        {
            string buildPath = GetArg("-customBuildPath") ?? "build/Android/NovaSpace.apk";
            PerformAndroidBuildInternal(buildPath);
        }

        private static void PerformAndroidBuildInternal(string outputPath)
        {
            // 1. Ensure main scene is generated and registered
            NovaSpaceSceneBuilder.BuildMainScene();
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(ScenePath, true)
            };

            // 2. Configure Android 8.0+ (API 26) 60 FPS settings
            PlayerSettings.companyName = "NovaSpace";
            PlayerSettings.productName = "NovaSpace";
            PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.novaspace.xr");
            PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel26;
            PlayerSettings.Android.targetSdkVersion = (AndroidSdkVersions)34;
            PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
            PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
            EditorUserBuildSettings.buildAppBundle = false;

            string dir = Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            var options = new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                locationPathName = outputPath,
                target = BuildTarget.Android,
                options = BuildOptions.None
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new Exception($"[NovaSpace] Android APK build failed: {report.summary.result}");
            }

            Debug.Log($"[NovaSpace] Android APK built successfully at {outputPath} ({report.summary.totalSize / (1024f * 1024f):F2} MB)");
        }

        private static string GetArg(string name)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i < args.Length - 1; i++)
            {
                if (args[i] == name)
                {
                    return args[i + 1];
                }
            }
            return null;
        }
    }
}

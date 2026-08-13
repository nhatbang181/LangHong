using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace LangHong.Bootstrap.Editor
{
    public static class BuildCommands
    {
        public static void ValidateProject()
        {
            var enabledScenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).ToArray();
            if (enabledScenes.Length != 1 || enabledScenes[0].path != ProjectSetup.BootstrapScenePath)
            {
                throw new InvalidOperationException("Exactly one Phase 0 Bootstrap scene must be enabled.");
            }

            if (!File.Exists(ProjectSetup.BootstrapScenePath))
            {
                throw new FileNotFoundException("Bootstrap scene does not exist.", ProjectSetup.BootstrapScenePath);
            }
        }

        public static void BuildWindowsClient()
        {
            ValidateProject();
            Build(
                BuildTarget.StandaloneWindows64,
                StandaloneBuildSubtarget.Player,
                ResolveOutputPath("windows-client", "LangHong.exe"));
        }

        public static void BuildAndroidClient()
        {
            ValidateProject();
            Build(
                BuildTarget.Android,
                StandaloneBuildSubtarget.Player,
                ResolveOutputPath("android-client", "LangHong-dev.apk"));
        }

        public static void BuildLinuxDedicatedServer()
        {
            ValidateProject();
            Build(
                BuildTarget.StandaloneLinux64,
                StandaloneBuildSubtarget.Server,
                ResolveOutputPath("linux-server", "LangHong.Server"));
        }

        private static void Build(BuildTarget target, StandaloneBuildSubtarget subtarget, string outputPath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            var options = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(scene => scene.enabled).Select(scene => scene.path).ToArray(),
                locationPathName = outputPath,
                target = target,
                subtarget = (int)subtarget,
                options = BuildOptions.StrictMode
            };

            var report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Build failed: target={target}, result={report.summary.result}, errors={report.summary.totalErrors}");
            }
        }

        private static string ResolveOutputPath(string artifactName, string executableName)
        {
            var configuredRoot = Environment.GetEnvironmentVariable("LANGHONG_BUILD_OUTPUT");
            var outputRoot = string.IsNullOrWhiteSpace(configuredRoot)
                ? Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "..", "artifacts", "builds"))
                : Path.GetFullPath(configuredRoot);
            return Path.Combine(outputRoot, artifactName, executableName);
        }
    }
}

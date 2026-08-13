using System;
using System.IO;
using UnityEditor;
using UnityEngine;

namespace LangHong.Bootstrap.Editor
{
    public static class ProjectSetup
    {
        public const string BootstrapScenePath = "Assets/_Project/Bootstrap/Client/Scenes/Bootstrap.unity";
        private const string ProjectSettingsAssetFolder = "Assets/_Project/Settings";

        [MenuItem("Làng Hóng/Setup/Apply Phase 0 Scaffold")]
        public static void Apply()
        {
            EnsureFolder("Assets/_Project");
            EnsureFolder("Assets/_Project/Bootstrap");
            EnsureFolder("Assets/_Project/Bootstrap/Client");
            EnsureFolder("Assets/_Project/Bootstrap/Client/Scenes");
            EnsureFolder(ProjectSettingsAssetFolder);

            MoveIfPresent("Assets/Scenes/SampleScene.unity", BootstrapScenePath);
            MoveFolderChildrenIfPresent("Assets/Settings", ProjectSettingsAssetFolder);
            MoveIfPresent("Assets/DefaultVolumeProfile.asset", ProjectSettingsAssetFolder + "/DefaultVolumeProfile.asset");
            MoveIfPresent("Assets/InputSystem_Actions.inputactions", ProjectSettingsAssetFolder + "/InputSystem_Actions.inputactions");
            MoveIfPresent(
                "Assets/UniversalRenderPipelineGlobalSettings.asset",
                ProjectSettingsAssetFolder + "/UniversalRenderPipelineGlobalSettings.asset");

            if (!File.Exists(BootstrapScenePath))
            {
                throw new InvalidOperationException("Bootstrap scene is missing after project setup.");
            }

            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(BootstrapScenePath, true)
            };

            PlayerSettings.companyName = "Lang Hong Studio";
            PlayerSettings.productName = "Làng Hóng";
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("Phase 0 project scaffold applied successfully.");
        }

        private static void MoveFolderChildrenIfPresent(string sourceFolder, string destinationFolder)
        {
            if (!AssetDatabase.IsValidFolder(sourceFolder))
            {
                return;
            }

            foreach (var sourcePath in AssetDatabase.FindAssets(string.Empty, new[] { sourceFolder }))
            {
                var assetPath = AssetDatabase.GUIDToAssetPath(sourcePath);
                if (AssetDatabase.IsValidFolder(assetPath))
                {
                    continue;
                }

                var relativePath = assetPath.Substring(sourceFolder.Length + 1);
                var destinationPath = destinationFolder + "/" + relativePath;
                EnsureFolder(Path.GetDirectoryName(destinationPath)?.Replace('\\', '/'));
                MoveIfPresent(assetPath, destinationPath);
            }

            if (AssetDatabase.FindAssets(string.Empty, new[] { sourceFolder }).Length == 0)
            {
                AssetDatabase.DeleteAsset(sourceFolder);
            }
        }

        private static void MoveIfPresent(string sourcePath, string destinationPath)
        {
            if (AssetDatabase.LoadMainAssetAtPath(sourcePath) == null)
            {
                return;
            }

            if (AssetDatabase.LoadMainAssetAtPath(destinationPath) != null)
            {
                return;
            }

            var error = AssetDatabase.MoveAsset(sourcePath, destinationPath);
            if (!string.IsNullOrEmpty(error))
            {
                throw new InvalidOperationException($"Cannot move '{sourcePath}' to '{destinationPath}': {error}");
            }
        }

        private static void EnsureFolder(string path)
        {
            if (string.IsNullOrWhiteSpace(path) || AssetDatabase.IsValidFolder(path))
            {
                return;
            }

            var parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
            var name = Path.GetFileName(path);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, name);
        }
    }
}

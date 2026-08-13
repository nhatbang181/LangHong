using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.U2D.Animation;

namespace LangHong.Combat.Presentation.Editor
{
    /// <summary>
    /// Builds the Phase 0 intact-sprite benchmark. Flattened pixel art is never skinned or meshed:
    /// shared fallback clips move the complete visual, while production actions can replace complete
    /// frames without changing the skin-selection contract.
    /// </summary>
    public static class CombatRigBenchmarkBuilder
    {
        private const string ConfigArgument = "-combatRigConfig";
        private const string VisualRootName = "VisualRoot";

        [Serializable]
        private sealed class RigProfile
        {
            public int schemaVersion;
            public string profileId;
            public float pixelsPerUnit;
            public int sourceCanvasSizePixels;
            public string[] skinLabels;
            public SkinSource[] skins;
            public ActionConfig[] actions;
            public PresentationConfig presentation;
            public OutputPaths output;
            public AnimationConfig animation;
        }

        [Serializable]
        private sealed class SkinSource
        {
            public string label;
            public string category;
            public string spritePath;
            public string sha256;
        }

        [Serializable]
        private sealed class ActionConfig
        {
            public string id;
            public bool loop;
            public float[] frameDurationsSeconds;
            public ActionSkinFrames[] skins;
        }

        [Serializable]
        private sealed class ActionSkinFrames
        {
            public string label;
            public FrameSource[] frames;
        }

        [Serializable]
        private sealed class FrameSource
        {
            public string spritePath;
            public string sha256;
        }

        [Serializable]
        private sealed class PresentationConfig
        {
            public int[] pivotPixels;
            public bool alphaSilhouetteMustMatch;
            public string alphaSilhouetteSha256;
            public bool internalDeformationAllowed;
            public string actionAuthoringMode;
        }

        [Serializable]
        private sealed class OutputPaths
        {
            public string spriteLibraryAssetPath;
            public string unlitMaterialPath;
            public string prefabPath;
            public string idleClipPath;
            public string runClipPath;
            public string attackClipPath;
            public string controllerPath;
            public string benchmarkScenePath;
            public string neutralEvidenceScreenshotPath;
            public string evidenceScreenshotPath;
            public string evidenceJsonPath;
        }

        [Serializable]
        private sealed class AnimationConfig
        {
            public string moveSpeedParameter;
            public string attackTriggerParameter;
            public float idleDurationSeconds;
            public float runDurationSeconds;
            public float attackDurationSeconds;
        }

        [Serializable]
        private sealed class Evidence
        {
            public int schemaVersion = 5;
            public string profileId;
            public string generatedAtUtc;
            public int semanticSpriteCount;
            public int spriteSkinCount;
            public int deformationBoneCount;
            public int actionFrameCountPerSkin;
            public string[] actionIds;
            public string[] skinLabels;
            public string[] sharedClips;
            public string prefabPath;
            public string benchmarkScenePath;
            public string neutralScreenshotPath;
            public string screenshotPath;
            public string presentationContract;
            public string sourceFidelityContract;
            public string status;
        }

        [MenuItem("Làng Hóng/Art/Build Phase 0 Combat Rig Benchmark")]
        public static void BuildFromMenu()
        {
            var selected = EditorUtility.OpenFilePanel("Select combat rig profile", ProjectRoot(), "json");
            if (!string.IsNullOrEmpty(selected))
            {
                Build(selected);
            }
        }

        public static void BuildFromCommandLine()
        {
            var args = Environment.GetCommandLineArgs();
            var index = Array.IndexOf(args, ConfigArgument);
            if (index < 0 || index + 1 >= args.Length)
            {
                throw new InvalidOperationException($"Missing required command-line argument {ConfigArgument} <path>.");
            }

            Build(args[index + 1]);
        }

        private static void Build(string configPath)
        {
            var resolvedConfigPath = Path.GetFullPath(configPath);
            var profile = JsonUtility.FromJson<RigProfile>(File.ReadAllText(resolvedConfigPath));
            ValidateProfile(profile);
            ValidateSourceContract(profile);
            ValidateActionSources(profile);

            foreach (var skin in profile.skins)
            {
                ConfigureIntactSprite(profile, skin);
            }

            foreach (var frame in profile.actions.SelectMany(x => x.skins).SelectMany(x => x.frames))
            {
                ConfigureIntactSprite(profile, frame.spritePath);
            }

            var library = CreateSpriteLibrary(profile);
            var controller = CreateAnimationAssets(profile);
            var material = CreateSpriteMaterial(profile.output.unlitMaterialPath);
            var prefab = CreatePrefab(profile, library, controller, material);
            CreateBenchmarkScene(profile, prefab);
            WriteEvidence(profile);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"Complete-frame combat animation benchmark built from {resolvedConfigPath}");
        }

        private static void ValidateProfile(RigProfile profile)
        {
            if (profile == null || profile.schemaVersion != 5 || string.IsNullOrWhiteSpace(profile.profileId))
            {
                throw new InvalidDataException("Combat rig profile schemaVersion 5 and profileId are required.");
            }

            if (profile.pixelsPerUnit <= 0f || profile.sourceCanvasSizePixels <= 0 ||
                profile.skinLabels == null || profile.skinLabels.Length != 2 ||
                profile.skins == null || profile.skins.Length != 2 || profile.presentation == null)
            {
                throw new InvalidDataException("Intact-sprite presentation requires positive scale, two skins and a presentation contract.");
            }

            if (!profile.skinLabels.SequenceEqual(profile.skins.Select(x => x.label), StringComparer.Ordinal))
            {
                throw new InvalidDataException("skinLabels must match skins in the same deterministic order.");
            }

            if (profile.skins.Any(x => string.IsNullOrWhiteSpace(x.label) || string.IsNullOrWhiteSpace(x.category) ||
                                       string.IsNullOrWhiteSpace(x.spritePath) || string.IsNullOrWhiteSpace(x.sha256)) ||
                profile.skins.Select(x => x.category).Distinct(StringComparer.Ordinal).Count() != 1)
            {
                throw new InvalidDataException("Both skins must define hashes and use one shared whole-body Sprite Library category.");
            }

            if (profile.actions == null || profile.actions.Length != 3 ||
                !profile.actions.Select(x => x.id).SequenceEqual(new[] { "Idle", "Run", "Attack" }, StringComparer.Ordinal))
            {
                throw new InvalidDataException("Schema 5 requires deterministic Idle, Run and Attack complete-frame actions.");
            }

            foreach (var action in profile.actions)
            {
                if (action.skins == null || action.skins.Length != profile.skinLabels.Length ||
                    !action.skins.Select(x => x.label).SequenceEqual(profile.skinLabels, StringComparer.Ordinal) ||
                    action.frameDurationsSeconds == null || action.frameDurationsSeconds.Length == 0 ||
                    action.frameDurationsSeconds.Any(x => x <= 0f))
                {
                    throw new InvalidDataException($"Action {action.id} has an invalid skin/timing contract.");
                }

                foreach (var skinFrames in action.skins)
                {
                    if (skinFrames.frames == null || skinFrames.frames.Length != action.frameDurationsSeconds.Length ||
                        skinFrames.frames.Any(x => string.IsNullOrWhiteSpace(x.spritePath) || string.IsNullOrWhiteSpace(x.sha256)))
                    {
                        throw new InvalidDataException($"Action {action.id}/{skinFrames.label} must provide one hashed sprite per duration.");
                    }
                }
            }

            ValidatePoint(profile.presentation.pivotPixels, profile.sourceCanvasSizePixels, "presentation.pivotPixels");
            if (profile.presentation.internalDeformationAllowed ||
                !string.Equals(profile.presentation.actionAuthoringMode, "complete_frame_swap", StringComparison.Ordinal))
            {
                throw new InvalidDataException("Flattened combat sprites must disable internal deformation and use complete_frame_swap actions.");
            }

            if (profile.animation == null || string.IsNullOrWhiteSpace(profile.animation.moveSpeedParameter) ||
                string.IsNullOrWhiteSpace(profile.animation.attackTriggerParameter) ||
                profile.animation.idleDurationSeconds <= 0f || profile.animation.runDurationSeconds <= 0f ||
                profile.animation.attackDurationSeconds <= 0f || profile.output == null ||
                string.IsNullOrWhiteSpace(profile.output.attackClipPath))
            {
                throw new InvalidDataException("Intact-sprite presentation requires positive Idle/Run/Attack durations and typed output paths.");
            }
        }

        private static void ValidatePoint(int[] point, int canvasSize, string label)
        {
            if (point == null || point.Length != 2 || point[0] < 0 || point[0] >= canvasSize ||
                point[1] < 0 || point[1] >= canvasSize)
            {
                throw new InvalidDataException($"{label} must contain two top-left source-pixel coordinates.");
            }
        }

        private static void ValidateSourceContract(RigProfile profile)
        {
            byte[] firstAlpha = null;
            foreach (var skin in profile.skins)
            {
                var path = ResolveProjectPath(skin.spritePath);
                if (!File.Exists(path))
                {
                    throw new FileNotFoundException($"Whole-body sprite is missing: {skin.spritePath}");
                }

                var fileBytes = File.ReadAllBytes(path);
                var sourceHash = ComputeSha256(fileBytes);
                if (!string.Equals(sourceHash, skin.sha256, StringComparison.OrdinalIgnoreCase))
                {
                    throw new InvalidDataException($"Source hash drift for {skin.label}: expected {skin.sha256}, got {sourceHash}.");
                }

                var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                try
                {
                    if (!texture.LoadImage(fileBytes, false) || texture.width != profile.sourceCanvasSizePixels ||
                        texture.height != profile.sourceCanvasSizePixels)
                    {
                        throw new InvalidDataException($"{skin.label} must be a {profile.sourceCanvasSizePixels}px square RGBA sprite.");
                    }

                    var pixels = texture.GetPixels32();
                    var alpha = new byte[pixels.Length];
                    var alphaIndex = 0;
                    for (var topY = 0; topY < texture.height; topY++)
                    {
                        var bottomY = texture.height - 1 - topY;
                        for (var x = 0; x < texture.width; x++)
                        {
                            alpha[alphaIndex++] = pixels[bottomY * texture.width + x].a;
                        }
                    }

                    var alphaHash = ComputeSha256(alpha);
                    if (!string.Equals(alphaHash, profile.presentation.alphaSilhouetteSha256, StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidDataException($"Alpha silhouette drift for {skin.label}: {alphaHash}.");
                    }

                    if (profile.presentation.alphaSilhouetteMustMatch && firstAlpha != null && !firstAlpha.SequenceEqual(alpha))
                    {
                        throw new InvalidDataException("Skin variants must preserve the exact whole-body alpha silhouette.");
                    }

                    firstAlpha = alpha;
                }
                finally
                {
                    UnityEngine.Object.DestroyImmediate(texture);
                }
            }
        }

        private static void ValidateActionSources(RigProfile profile)
        {
            foreach (var action in profile.actions)
            {
                for (var frameIndex = 0; frameIndex < action.frameDurationsSeconds.Length; frameIndex++)
                {
                    byte[] firstAlpha = null;
                    foreach (var skinFrames in action.skins)
                    {
                        var frame = skinFrames.frames[frameIndex];
                        var path = ResolveProjectPath(frame.spritePath);
                        if (!File.Exists(path))
                        {
                            throw new FileNotFoundException($"Action frame is missing: {frame.spritePath}");
                        }

                        var fileBytes = File.ReadAllBytes(path);
                        var actualHash = ComputeSha256(fileBytes);
                        if (!string.Equals(actualHash, frame.sha256, StringComparison.OrdinalIgnoreCase))
                        {
                            throw new InvalidDataException($"Action frame hash drift for {action.id}/{skinFrames.label}/{frameIndex}: {actualHash}.");
                        }

                        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                        try
                        {
                            if (!texture.LoadImage(fileBytes, false) || texture.width != profile.sourceCanvasSizePixels ||
                                texture.height != profile.sourceCanvasSizePixels)
                            {
                                throw new InvalidDataException($"{frame.spritePath} must be a {profile.sourceCanvasSizePixels}px square RGBA sprite.");
                            }

                            var pixels = texture.GetPixels32();
                            var alpha = pixels.Select(x => x.a).ToArray();
                            if (firstAlpha != null && !firstAlpha.SequenceEqual(alpha))
                            {
                                throw new InvalidDataException($"Palette skin changed alpha in {action.id} frame {frameIndex + 1}.");
                            }

                            firstAlpha = alpha;
                        }
                        finally
                        {
                            UnityEngine.Object.DestroyImmediate(texture);
                        }
                    }
                }
            }
        }

        private static string ComputeSha256(byte[] bytes)
        {
            using (var sha = SHA256.Create())
            {
                return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-", string.Empty).ToLowerInvariant();
            }
        }

        private static void ConfigureIntactSprite(RigProfile profile, SkinSource skin)
        {
            ConfigureIntactSprite(profile, skin.spritePath);
        }

        private static void ConfigureIntactSprite(RigProfile profile, string spritePath)
        {
            var importer = AssetImporter.GetAtPath(spritePath) as TextureImporter;
            if (importer == null)
            {
                throw new FileNotFoundException($"Sprite texture is missing or not imported: {spritePath}");
            }

            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = profile.pixelsPerUnit;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            var settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            settings.spriteMeshType = SpriteMeshType.FullRect;
            settings.spriteAlignment = (int)SpriteAlignment.Custom;
            settings.spritePivot = ToNormalizedPivot(profile.presentation.pivotPixels, profile.sourceCanvasSizePixels);
            importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }

        private static Vector2 ToNormalizedPivot(int[] topLeftPoint, int canvasSize)
        {
            return new Vector2(topLeftPoint[0] / (float)canvasSize, 1f - topLeftPoint[1] / (float)canvasSize);
        }

        private static SpriteLibraryAsset CreateSpriteLibrary(RigProfile profile)
        {
            EnsureAssetFolder(Path.GetDirectoryName(profile.output.spriteLibraryAssetPath));
            DeleteIfPresent(profile.output.spriteLibraryAssetPath);
            var library = ScriptableObject.CreateInstance<SpriteLibraryAsset>();
            foreach (var skin in profile.skins)
            {
                library.AddCategoryLabel(LoadSprite(skin.spritePath), skin.category, skin.label);
            }

            foreach (var action in profile.actions)
            {
                for (var frameIndex = 0; frameIndex < action.frameDurationsSeconds.Length; frameIndex++)
                {
                    var category = $"action/{action.id.ToLowerInvariant()}/{frameIndex + 1:D2}";
                    foreach (var skinFrames in action.skins)
                    {
                        library.AddCategoryLabel(
                            LoadSprite(skinFrames.frames[frameIndex].spritePath),
                            category,
                            skinFrames.label);
                    }
                }
            }

            AssetDatabase.CreateAsset(library, profile.output.spriteLibraryAssetPath);
            return library;
        }

        private static AnimatorController CreateAnimationAssets(RigProfile profile)
        {
            EnsureAssetFolder(Path.GetDirectoryName(profile.output.idleClipPath));
            DeleteIfPresent(profile.output.idleClipPath);
            DeleteIfPresent(profile.output.runClipPath);
            DeleteIfPresent(profile.output.attackClipPath);
            DeleteIfPresent(profile.output.controllerPath);

            var idle = CreateFrameSwapClip(profile.actions[0], 0);
            var run = CreateFrameSwapClip(profile.actions[1], 1);
            var attack = CreateFrameSwapClip(profile.actions[2], 2);
            AssetDatabase.CreateAsset(idle, profile.output.idleClipPath);
            AssetDatabase.CreateAsset(run, profile.output.runClipPath);
            AssetDatabase.CreateAsset(attack, profile.output.attackClipPath);

            var controller = AnimatorController.CreateAnimatorControllerAtPath(profile.output.controllerPath);
            controller.AddParameter(profile.animation.moveSpeedParameter, AnimatorControllerParameterType.Float);
            controller.AddParameter(profile.animation.attackTriggerParameter, AnimatorControllerParameterType.Trigger);
            var stateMachine = controller.layers[0].stateMachine;
            var idleState = stateMachine.AddState("Idle");
            var runState = stateMachine.AddState("Run");
            var attackState = stateMachine.AddState("Attack");
            idleState.motion = idle;
            runState.motion = run;
            attackState.motion = attack;
            stateMachine.defaultState = idleState;

            var toRun = idleState.AddTransition(runState);
            toRun.hasExitTime = false;
            toRun.duration = 0.08f;
            toRun.AddCondition(AnimatorConditionMode.Greater, 0.1f, profile.animation.moveSpeedParameter);
            var toIdle = runState.AddTransition(idleState);
            toIdle.hasExitTime = false;
            toIdle.duration = 0.08f;
            toIdle.AddCondition(AnimatorConditionMode.Less, 0.1f, profile.animation.moveSpeedParameter);

            var toAttack = stateMachine.AddAnyStateTransition(attackState);
            toAttack.hasExitTime = false;
            toAttack.duration = 0.04f;
            toAttack.canTransitionToSelf = false;
            toAttack.AddCondition(AnimatorConditionMode.If, 0f, profile.animation.attackTriggerParameter);

            var attackToIdle = attackState.AddTransition(idleState);
            attackToIdle.hasExitTime = true;
            attackToIdle.exitTime = 1f;
            attackToIdle.duration = 0.06f;
            return controller;
        }

        private static Material CreateSpriteMaterial(string assetPath)
        {
            if (string.IsNullOrWhiteSpace(assetPath))
            {
                throw new InvalidDataException("Combat rig profile requires output.unlitMaterialPath.");
            }

            EnsureAssetFolder(Path.GetDirectoryName(assetPath));
            DeleteIfPresent(assetPath);
            var shader = Shader.Find("LangHong/Combat Sprite Unlit");
            if (shader == null)
            {
                throw new InvalidOperationException("LangHong/Combat Sprite Unlit shader is unavailable.");
            }

            var material = new Material(shader) { name = "Phase0VillagerCombatUnlit" };
            AssetDatabase.CreateAsset(material, assetPath);
            return material;
        }

        private static AnimationClip CreateFrameSwapClip(ActionConfig action, int actionIndex)
        {
            var clip = new AnimationClip
            {
                name = $"Shared_{action.id}_CompleteFrames",
                frameRate = 60f,
                wrapMode = action.loop ? WrapMode.Loop : WrapMode.Once
            };
            var settings = AnimationUtility.GetAnimationClipSettings(clip);
            settings.loopTime = action.loop;
            AnimationUtility.SetAnimationClipSettings(clip, settings);

            var actionKeys = new[] { new Keyframe(0f, actionIndex), new Keyframe(TotalDuration(action), actionIndex) };
            SetSteppedPresenterCurve(clip, "actionIndex", actionKeys);

            var frameKeys = new Keyframe[action.frameDurationsSeconds.Length + 1];
            var time = 0f;
            for (var frameIndex = 0; frameIndex < action.frameDurationsSeconds.Length; frameIndex++)
            {
                frameKeys[frameIndex] = new Keyframe(time, frameIndex);
                time += action.frameDurationsSeconds[frameIndex];
            }

            frameKeys[frameKeys.Length - 1] = new Keyframe(
                time,
                action.loop ? 0f : action.frameDurationsSeconds.Length - 1);
            SetSteppedPresenterCurve(clip, "frameIndex", frameKeys);
            return clip;
        }

        private static float TotalDuration(ActionConfig action)
        {
            return action.frameDurationsSeconds.Sum();
        }

        private static void SetSteppedPresenterCurve(AnimationClip clip, string propertyName, Keyframe[] keys)
        {
            var curve = new AnimationCurve(keys);
            for (var index = 0; index < curve.length; index++)
            {
                AnimationUtility.SetKeyLeftTangentMode(curve, index, AnimationUtility.TangentMode.Constant);
                AnimationUtility.SetKeyRightTangentMode(curve, index, AnimationUtility.TangentMode.Constant);
            }

            AnimationUtility.SetEditorCurve(
                clip,
                EditorCurveBinding.FloatCurve(VisualRootName, typeof(CombatFrameSwapPresenter), propertyName),
                curve);
        }

        private static GameObject CreatePrefab(
            RigProfile profile,
            SpriteLibraryAsset library,
            RuntimeAnimatorController controller,
            Material material)
        {
            EnsureAssetFolder(Path.GetDirectoryName(profile.output.prefabPath));
            var root = new GameObject("Phase0VillagerCombatIntactSprite");
            var spriteLibrary = root.AddComponent<SpriteLibrary>();
            spriteLibrary.spriteLibraryAsset = library;

            var visualRoot = new GameObject(VisualRootName);
            visualRoot.transform.SetParent(root.transform, false);
            var renderer = visualRoot.AddComponent<SpriteRenderer>();
            renderer.sprite = LoadSprite(profile.skins[0].spritePath);
            renderer.sharedMaterial = material;
            var resolver = visualRoot.AddComponent<SpriteResolver>();
            if (!resolver.SetCategoryAndLabel(profile.skins[0].category, profile.skins[0].label))
            {
                throw new InvalidDataException("Whole-body Sprite Resolver could not resolve the default skin.");
            }
            var frameSwapPresenter = visualRoot.AddComponent<CombatFrameSwapPresenter>();
            frameSwapPresenter.ConfigureForEditor(BuildFrameSets(profile), profile.skins[0].label);

            var animator = root.AddComponent<Animator>();
            animator.runtimeAnimatorController = controller;
            var selector = root.AddComponent<CombatRigSkinSelector>();
            selector.ConfigureForEditor(new[] { resolver }, new[] { frameSwapPresenter }, profile.skins[0].label);

            var prefab = PrefabUtility.SaveAsPrefabAsset(root, profile.output.prefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static CombatFrameSwapPresenter.SkinFrames[] BuildFrameSets(RigProfile profile)
        {
            return profile.skinLabels.Select(skinLabel => new CombatFrameSwapPresenter.SkinFrames
            {
                skinLabel = skinLabel,
                actions = profile.actions.Select(action =>
                {
                    var skinFrames = action.skins.Single(x => x.label == skinLabel);
                    return new CombatFrameSwapPresenter.ActionFrames
                    {
                        actionId = action.id,
                        frames = skinFrames.frames.Select(x => LoadSprite(x.spritePath)).ToArray()
                    };
                }).ToArray()
            }).ToArray();
        }

        private static void CreateBenchmarkScene(RigProfile profile, GameObject prefab)
        {
            EnsureAssetFolder(Path.GetDirectoryName(profile.output.benchmarkScenePath));
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var cameraObject = new GameObject("EvidenceCamera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.10f, 0.105f, 0.12f, 1f);
            camera.orthographic = true;
            camera.orthographicSize = 1.55f;
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);

            var skinA = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            skinA.name = "SkinA_SharedAttack";
            skinA.transform.position = new Vector3(-0.8f, -0.55f, 0f);
            skinA.GetComponent<CombatRigSkinSelector>().ApplySkin(profile.skinLabels[0]);
            var skinB = (GameObject)PrefabUtility.InstantiatePrefab(prefab, scene);
            skinB.name = "SkinB_SharedRun";
            skinB.transform.position = new Vector3(0.8f, -0.55f, 0f);
            skinB.GetComponent<CombatRigSkinSelector>().ApplySkin(profile.skinLabels[1]);

            RenderEvidence(camera, ResolveProjectPath(profile.output.neutralEvidenceScreenshotPath));

            AnimationMode.StartAnimationMode();
            AnimationMode.SampleAnimationClip(
                skinA,
                AssetDatabase.LoadAssetAtPath<AnimationClip>(profile.output.attackClipPath),
                profile.animation.attackDurationSeconds * 0.48f);
            AnimationMode.SampleAnimationClip(
                skinB,
                AssetDatabase.LoadAssetAtPath<AnimationClip>(profile.output.runClipPath),
                profile.animation.runDurationSeconds * 0.25f);
            RenderEvidence(camera, ResolveProjectPath(profile.output.evidenceScreenshotPath));
            AnimationMode.StopAnimationMode();

            EditorSceneManager.SaveScene(scene, profile.output.benchmarkScenePath);
        }

        private static void RenderEvidence(Camera camera, string outputPath)
        {
            if (SystemInfo.graphicsDeviceType == GraphicsDeviceType.Null)
            {
                throw new InvalidOperationException("Evidence capture requires a graphics device; rerun without -nographics.");
            }

            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            var renderTexture = new RenderTexture(1280, 720, 24, RenderTextureFormat.ARGB32);
            if (!renderTexture.Create())
            {
                UnityEngine.Object.DestroyImmediate(renderTexture);
                throw new InvalidOperationException("Could not create the evidence RenderTexture.");
            }

            var previous = RenderTexture.active;
            camera.targetTexture = renderTexture;
            camera.Render();
            RenderTexture.active = renderTexture;
            var image = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGBA32, false);
            image.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
            image.Apply();
            File.WriteAllBytes(outputPath, image.EncodeToPNG());
            camera.targetTexture = null;
            RenderTexture.active = previous;
            UnityEngine.Object.DestroyImmediate(image);
            renderTexture.Release();
            UnityEngine.Object.DestroyImmediate(renderTexture);
        }

        private static void WriteEvidence(RigProfile profile)
        {
            var outputPath = ResolveProjectPath(profile.output.evidenceJsonPath);
            Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
            var evidence = new Evidence
            {
                profileId = profile.profileId,
                generatedAtUtc = DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture),
                semanticSpriteCount = 1,
                spriteSkinCount = 0,
                deformationBoneCount = 0,
                actionFrameCountPerSkin = profile.actions.Sum(x => x.frameDurationsSeconds.Length),
                actionIds = profile.actions.Select(x => x.id).ToArray(),
                skinLabels = profile.skinLabels,
                sharedClips = new[] { profile.output.idleClipPath, profile.output.runClipPath, profile.output.attackClipPath },
                prefabPath = profile.output.prefabPath,
                benchmarkScenePath = profile.output.benchmarkScenePath,
                neutralScreenshotPath = profile.output.neutralEvidenceScreenshotPath,
                screenshotPath = profile.output.evidenceScreenshotPath,
                presentationContract = "one_renderer_no_mesh_no_bones_shared_timing_complete_frame_actions",
                sourceFidelityContract = "neutral_source_locked_and_each_palette_variant_frame_preserves_source_alpha",
                status = "generated_action_frame_candidate_pending_user_run_and_human_art_review"
            };
            File.WriteAllText(outputPath, JsonUtility.ToJson(evidence, true) + Environment.NewLine);
        }

        private static Sprite LoadSprite(string path)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if (sprite == null)
            {
                throw new FileNotFoundException($"Could not load sprite at {path}");
            }

            return sprite;
        }

        private static void DeleteIfPresent(string assetPath)
        {
            if (AssetDatabase.LoadMainAssetAtPath(assetPath) != null)
            {
                AssetDatabase.DeleteAsset(assetPath);
            }
        }

        private static void EnsureAssetFolder(string assetFolder)
        {
            if (string.IsNullOrEmpty(assetFolder))
            {
                return;
            }

            Directory.CreateDirectory(Path.Combine(ProjectRoot(), assetFolder));
            AssetDatabase.Refresh();
        }

        private static string ResolveProjectPath(string relativePath)
        {
            return Path.GetFullPath(Path.Combine(ProjectRoot(), relativePath));
        }

        private static string ProjectRoot()
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        }
    }
}

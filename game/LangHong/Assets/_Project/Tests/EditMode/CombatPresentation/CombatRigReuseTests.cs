using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.U2D.Animation;
using Object = UnityEngine.Object;

namespace LangHong.Combat.Presentation.Tests
{
    public sealed class CombatRigReuseTests
    {
        private const string PrefabPath = "Assets/_Project/Art/Characters/Phase0Villager/Combat/Rig/Phase0VillagerCombatRig.prefab";
        private const string ProfileRelativePath = "../../../config/art/rig-profiles/phase0-villager-combat-rig.v0.1.json";
        private const string VisualRootPath = "VisualRoot";

        [Serializable]
        private sealed class RigProfile
        {
            public int schemaVersion;
            public SkinSource[] skins;
            public ActionConfig[] actions;
            public PresentationConfig presentation;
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
            public string alphaSilhouetteSha256;
            public bool internalDeformationAllowed;
            public string actionAuthoringMode;
        }

        [Test]
        public void Prefab_UsesOneFrameSwapPresenterWithoutSpriteSkin_AndBothSkinsResolve()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Assert.That(prefab, Is.Not.Null);
            Assert.That(prefab.GetComponentsInChildren<SpriteRenderer>(true), Has.Length.EqualTo(1));
            Assert.That(prefab.GetComponentsInChildren<SpriteResolver>(true), Has.Length.EqualTo(1));
            Assert.That(prefab.GetComponentsInChildren<CombatFrameSwapPresenter>(true), Has.Length.EqualTo(1));
            Assert.That(prefab.GetComponentsInChildren<SpriteSkin>(true), Is.Empty,
                "Flattened pixel art must never be passed through a weighted SpriteSkin mesh.");
            Assert.That(prefab.transform.Find(VisualRootPath), Is.Not.Null);

            var instance = Object.Instantiate(prefab);
            try
            {
                var selector = instance.GetComponent<CombatRigSkinSelector>();
                var renderer = instance.GetComponentInChildren<SpriteRenderer>();
                var resolver = instance.GetComponentInChildren<SpriteResolver>();
                var presenter = instance.GetComponentInChildren<CombatFrameSwapPresenter>();
                selector.ApplySkin("SkinA");
                var skinA = renderer.sprite;
                selector.ApplySkin("SkinB");
                var skinB = renderer.sprite;
                Assert.That(skinA, Is.Not.Null);
                Assert.That(skinB, Is.Not.Null);
                Assert.That(skinB, Is.Not.SameAs(skinA));
                Assert.That(resolver.GetLabel(), Is.EqualTo("SkinB"));
                Assert.That(presenter.SkinLabel, Is.EqualTo("SkinB"));
                Assert.That(presenter.ActionCount, Is.EqualTo(3));
            }
            finally
            {
                Object.DestroyImmediate(instance);
            }
        }

        [Test]
        public void TwoSkins_UseTheSameIdleRunAndAttackController()
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            var first = Object.Instantiate(prefab);
            var second = Object.Instantiate(prefab);
            try
            {
                first.GetComponent<CombatRigSkinSelector>().ApplySkin("SkinA");
                second.GetComponent<CombatRigSkinSelector>().ApplySkin("SkinB");
                var firstController = first.GetComponent<Animator>().runtimeAnimatorController;
                var secondController = second.GetComponent<Animator>().runtimeAnimatorController;
                Assert.That(firstController, Is.SameAs(secondController));

                var controller = firstController as AnimatorController;
                Assert.That(controller, Is.Not.Null);
                var motionPaths = controller.layers[0].stateMachine.states
                    .Select(x => AssetDatabase.GetAssetPath(x.state.motion))
                    .ToArray();
                CollectionAssert.AreEquivalent(new[]
                {
                    "Assets/_Project/Art/Characters/Phase0Villager/Combat/Rig/Animations/Phase0Villager_Idle.anim",
                    "Assets/_Project/Art/Characters/Phase0Villager/Combat/Rig/Animations/Phase0Villager_Run.anim",
                    "Assets/_Project/Art/Characters/Phase0Villager/Combat/Rig/Animations/Phase0Villager_Attack.anim"
                }, motionPaths);
            }
            finally
            {
                Object.DestroyImmediate(first);
                Object.DestroyImmediate(second);
            }
        }

        [Test]
        public void SharedAttack_IsOneShotPresentationOnly_AndDrivesOnlyFrameIndices()
        {
            const string attackPath = "Assets/_Project/Art/Characters/Phase0Villager/Combat/Rig/Animations/Phase0Villager_Attack.anim";
            var attack = AssetDatabase.LoadAssetAtPath<AnimationClip>(attackPath);
            Assert.That(attack, Is.Not.Null);
            var bindings = AnimationUtility.GetCurveBindings(attack);
            Assert.That(bindings, Has.Length.EqualTo(2));
            Assert.That(bindings.All(x => x.path == VisualRootPath && x.type == typeof(CombatFrameSwapPresenter)), Is.True);
            Assert.That(bindings.Select(x => x.propertyName), Is.EquivalentTo(new[] { "actionIndex", "frameIndex" }));
            Assert.That(AnimationUtility.GetAnimationEvents(attack), Is.Empty,
                "Gameplay timing must not be driven by AnimationEvents.");
            Assert.That(AnimationUtility.GetAnimationClipSettings(attack).loopTime, Is.False);
        }

        [Test]
        public void Schema5_ProvidesCompleteFrameFamilies_AndDisablesInternalDeformation()
        {
            var profilePath = Path.GetFullPath(Path.Combine(Application.dataPath, ProfileRelativePath));
            var profile = JsonUtility.FromJson<RigProfile>(File.ReadAllText(profilePath));
            Assert.That(profile.schemaVersion, Is.EqualTo(5));
            Assert.That(profile.skins, Has.Length.EqualTo(2));
            Assert.That(profile.skins.Select(x => x.category).Distinct(), Is.EquivalentTo(new[] { "body/complete" }));
            Assert.That(profile.actions.Select(x => x.id), Is.EqualTo(new[] { "Idle", "Run", "Attack" }));
            Assert.That(profile.actions.Select(x => x.frameDurationsSeconds.Length), Is.EqualTo(new[] { 4, 6, 6 }));
            Assert.That(profile.actions.All(x => x.skins.Length == 2), Is.True);
            Assert.That(profile.actions.SelectMany(x => x.skins)
                .All(x => x.frames.All(frame => !string.IsNullOrWhiteSpace(frame.spritePath) && frame.sha256.Length == 64)), Is.True);
            Assert.That(profile.presentation.alphaSilhouetteSha256, Is.Not.Empty);
            Assert.That(profile.presentation.internalDeformationAllowed, Is.False);
            Assert.That(profile.presentation.actionAuthoringMode, Is.EqualTo("complete_frame_swap"));

            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            Assert.That(prefab.GetComponentsInChildren<SpriteSkin>(true), Is.Empty);
            Assert.That(prefab.GetComponentsInChildren<Transform>(true)
                .Select(x => x.name), Is.EquivalentTo(new[] { prefab.name, VisualRootPath }));
        }
    }
}

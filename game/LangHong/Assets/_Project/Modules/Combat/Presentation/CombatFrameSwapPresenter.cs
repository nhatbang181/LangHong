using System;
using System.Linq;
using UnityEngine;

namespace LangHong.Combat.Presentation
{
    /// <summary>
    /// Presentation-only complete-frame player for flattened character art. Animator clips drive
    /// actionIndex/frameIndex; gameplay timing and hit authority remain outside this component.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class CombatFrameSwapPresenter : MonoBehaviour
    {
        private static readonly int MainTextureId = Shader.PropertyToID("_MainTex");

        [Serializable]
        public sealed class ActionFrames
        {
            public string actionId;
            public Sprite[] frames = Array.Empty<Sprite>();
        }

        [Serializable]
        public sealed class SkinFrames
        {
            public string skinLabel;
            public ActionFrames[] actions = Array.Empty<ActionFrames>();
        }

        [SerializeField] private string skinLabel = "SkinA";
        [SerializeField] private SkinFrames[] skins = Array.Empty<SkinFrames>();
        [SerializeField] private float actionIndex;
        [SerializeField] private float frameIndex;

        private SpriteRenderer spriteRenderer;
        private MaterialPropertyBlock materialProperties;

        public string SkinLabel => skinLabel;
        public int ActionCount => ResolveSkin(skinLabel)?.actions?.Length ?? 0;

        private void OnEnable()
        {
            ApplyFrame();
        }

        private void OnDidApplyAnimation()
        {
            ApplyFrame();
        }

        public void ApplySkin(string label)
        {
            if (string.IsNullOrWhiteSpace(label) || ResolveSkin(label) == null)
            {
                throw new ArgumentException($"Unknown complete-frame skin label: {label}", nameof(label));
            }

            skinLabel = label;
            ApplyFrame();
        }

        private void ApplyFrame()
        {
            var skin = ResolveSkin(skinLabel);
            if (skin?.actions == null || skin.actions.Length == 0)
            {
                return;
            }

            var resolvedActionIndex = Mathf.Clamp(Mathf.RoundToInt(actionIndex), 0, skin.actions.Length - 1);
            var frames = skin.actions[resolvedActionIndex]?.frames;
            if (frames == null || frames.Length == 0)
            {
                return;
            }

            var resolvedFrameIndex = Mathf.Clamp(Mathf.RoundToInt(frameIndex), 0, frames.Length - 1);
            var sprite = frames[resolvedFrameIndex];
            if (sprite == null)
            {
                return;
            }

            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }

            spriteRenderer.sprite = sprite;
            if (materialProperties == null)
            {
                materialProperties = new MaterialPropertyBlock();
            }

            spriteRenderer.GetPropertyBlock(materialProperties);
            materialProperties.SetTexture(MainTextureId, sprite.texture);
            spriteRenderer.SetPropertyBlock(materialProperties);
        }

        private SkinFrames ResolveSkin(string label)
        {
            return skins?.FirstOrDefault(x => x != null && string.Equals(x.skinLabel, label, StringComparison.Ordinal));
        }

#if UNITY_EDITOR
        public void ConfigureForEditor(SkinFrames[] frameSets, string initialSkinLabel)
        {
            skins = frameSets ?? Array.Empty<SkinFrames>();
            skinLabel = initialSkinLabel;
            actionIndex = 0f;
            frameIndex = 0f;
            ApplyFrame();
        }
#endif
    }
}

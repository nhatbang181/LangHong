using System;
using UnityEngine;
using UnityEngine.U2D.Animation;

namespace LangHong.Combat.Presentation
{
    /// <summary>
    /// Presentation-only skin switch. Gameplay state and hit timing must not depend on this component.
    /// </summary>
    public sealed class CombatRigSkinSelector : MonoBehaviour
    {
        private static readonly int MainTextureId = Shader.PropertyToID("_MainTex");

        [SerializeField] private string skinLabel = "SkinA";
        [SerializeField] private SpriteResolver[] spriteResolvers = Array.Empty<SpriteResolver>();
        [SerializeField] private CombatFrameSwapPresenter[] frameSwapPresenters = Array.Empty<CombatFrameSwapPresenter>();

        public string SkinLabel => skinLabel;

        private void OnEnable()
        {
            ApplySkin(skinLabel);
        }

        public void ApplySkin(string label)
        {
            if (string.IsNullOrWhiteSpace(label))
            {
                throw new ArgumentException("A non-empty Sprite Library label is required.", nameof(label));
            }

            skinLabel = label;
            foreach (var resolver in spriteResolvers)
            {
                if (resolver != null)
                {
                    resolver.SetCategoryAndLabel(resolver.GetCategory(), skinLabel);
                    BindResolvedTexture(resolver);
                }
            }

            foreach (var presenter in frameSwapPresenters)
            {
                if (presenter != null)
                {
                    presenter.ApplySkin(skinLabel);
                }
            }
        }

        private static void BindResolvedTexture(SpriteResolver resolver)
        {
            var spriteRenderer = resolver.GetComponent<SpriteRenderer>();
            if (spriteRenderer == null || spriteRenderer.sprite == null)
            {
                return;
            }

            var properties = new MaterialPropertyBlock();
            spriteRenderer.GetPropertyBlock(properties);
            properties.SetTexture(MainTextureId, spriteRenderer.sprite.texture);
            spriteRenderer.SetPropertyBlock(properties);
        }

#if UNITY_EDITOR
        public void ConfigureForEditor(
            SpriteResolver[] resolvers,
            CombatFrameSwapPresenter[] presenters,
            string initialLabel)
        {
            spriteResolvers = resolvers ?? Array.Empty<SpriteResolver>();
            frameSwapPresenters = presenters ?? Array.Empty<CombatFrameSwapPresenter>();
            skinLabel = initialLabel;
        }
#endif
    }
}

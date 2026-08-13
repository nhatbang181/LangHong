using System;
using UnityEngine;

namespace LangHong.World.Presentation
{
    [CreateAssetMenu(fileName = "DayNightVisualProfile", menuName = "Làng Hóng/World/Day Night Visual Profile")]
    public sealed class DayNightVisualProfileSO : ScriptableObject
    {
        [SerializeField] private Gradient globalLightColor;
        [SerializeField] private AnimationCurve globalLightIntensity;

        public Color EvaluateColor(float normalizedDayProgress)
        {
            if (globalLightColor == null)
            {
                throw new InvalidOperationException("Day/night color gradient is not configured.");
            }

            return globalLightColor.Evaluate(Mathf.Repeat(normalizedDayProgress, 1f));
        }

        public float EvaluateIntensity(float normalizedDayProgress)
        {
            if (globalLightIntensity == null || globalLightIntensity.length == 0)
            {
                throw new InvalidOperationException("Day/night intensity curve is not configured.");
            }

            return globalLightIntensity.Evaluate(Mathf.Repeat(normalizedDayProgress, 1f));
        }
    }
}

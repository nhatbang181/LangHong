using System;
using LangHong.World.Contracts;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace LangHong.World.Presentation
{
    public sealed class DayNightLightingPresenter : MonoBehaviour
    {
        [SerializeField] private LocalWorldRunner worldRunner;
        [SerializeField] private Light2D globalLight;
        [SerializeField] private DayNightVisualProfileSO visualProfile;

        private void OnEnable()
        {
            if (worldRunner == null || globalLight == null || visualProfile == null)
            {
                throw new InvalidOperationException(
                    "DayNightLightingPresenter requires a world runner, Global Light 2D and visual profile.");
            }

            worldRunner.StateAdvanced += Apply;
        }

        private void OnDisable()
        {
            if (worldRunner != null)
            {
                worldRunner.StateAdvanced -= Apply;
            }
        }

        private void Apply(WorldStateFrameV1 frame)
        {
            if (worldRunner.MinutesPerDay <= 0)
            {
                throw new InvalidOperationException("World clock must have a positive minutes-per-day value.");
            }

            var progress = frame.MinuteOfDay / (float)worldRunner.MinutesPerDay;
            globalLight.color = visualProfile.EvaluateColor(progress);
            globalLight.intensity = visualProfile.EvaluateIntensity(progress);
        }
    }
}

using System;
using LangHong.Foundation.DomainPrimitives;
using LangHong.World.Domain;
using UnityEngine;

namespace LangHong.World.Presentation
{
    [CreateAssetMenu(fileName = "WorldSimulationProfile", menuName = "Làng Hóng/World/Simulation Profile")]
    public sealed class WorldSimulationProfileSO : ScriptableObject
    {
        [Header("Runtime tick")]
        [SerializeField] private int simulationTicksPerSecond;
        [SerializeField] private int maximumCatchUpTicksPerFrame;

        [Header("Fixed-point movement")]
        [SerializeField] private int positionQPerWorldUnit;
        [SerializeField] private int maximumStepPerTickQ;
        [SerializeField] private int minimumPositionXQ;
        [SerializeField] private int maximumPositionXQ;
        [SerializeField] private int minimumPositionYQ;
        [SerializeField] private int maximumPositionYQ;
        [SerializeField] private int initialPositionXQ;
        [SerializeField] private int initialPositionYQ;
        [SerializeField] private CardinalDirection initialFacing;

        [Header("World clock")]
        [SerializeField] private int ticksPerGameMinute;
        [SerializeField] private int minutesPerDay;
        [SerializeField] private int dawnStartMinute;
        [SerializeField] private int dayStartMinute;
        [SerializeField] private int duskStartMinute;
        [SerializeField] private int nightStartMinute;
        [SerializeField] private uint initialDayIndex;
        [SerializeField] private int initialMinuteOfDay;

        public int SimulationTicksPerSecond => simulationTicksPerSecond;

        public int MaximumCatchUpTicksPerFrame => maximumCatchUpTicksPerFrame;

        public int PositionQPerWorldUnit => positionQPerWorldUnit;

        public int MinutesPerDay => minutesPerDay;

        public WorldMovementConfig CreateMovementConfig()
        {
            if (positionQPerWorldUnit <= 0)
            {
                throw new InvalidOperationException("Position Q per world unit must be positive.");
            }

            if (simulationTicksPerSecond <= 0 || maximumCatchUpTicksPerFrame <= 0)
            {
                throw new InvalidOperationException("World runtime tick settings must be positive.");
            }

            return new WorldMovementConfig(
                maximumStepPerTickQ,
                minimumPositionXQ,
                maximumPositionXQ,
                minimumPositionYQ,
                maximumPositionYQ);
        }

        public WorldTimeConfig CreateTimeConfig()
        {
            return new WorldTimeConfig(
                ticksPerGameMinute,
                minutesPerDay,
                dawnStartMinute,
                dayStartMinute,
                duskStartMinute,
                nightStartMinute);
        }

        public WorldSnapshot CreateInitialSnapshot()
        {
            var timeConfig = CreateTimeConfig();
            var time = new WorldTimeState(initialDayIndex, initialMinuteOfDay, 0);
            timeConfig.Validate(time);
            return new WorldSnapshot(
                new SimulationTick(0),
                new WorldActorState(initialPositionXQ, initialPositionYQ, initialFacing),
                time);
        }
    }
}

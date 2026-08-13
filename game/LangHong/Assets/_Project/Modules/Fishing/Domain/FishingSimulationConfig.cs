using System;

namespace LangHong.Fishing.Domain
{
    public sealed class FishingSimulationConfig
    {
        public FishingSimulationConfig(
            int maximumDistanceQ,
            int initialDistanceQ,
            int maximumTensionQ,
            int initialTensionQ,
            int lowTensionThresholdQ,
            int highTensionThresholdQ,
            int reelDistancePerTickQ,
            int releaseDistanceLossPerTickQ,
            int reelTensionGainPerTickQ,
            int releaseTensionRecoveryPerTickQ,
            int breakGraceTicks,
            int slackGraceTicks,
            int maximumFightTicks,
            int maximumFishDistancePullPerTickQ,
            int maximumFishTensionPressurePerTickQ)
        {
            RequirePositive(maximumDistanceQ, nameof(maximumDistanceQ));
            RequireInRange(initialDistanceQ, 1, maximumDistanceQ, nameof(initialDistanceQ));
            RequirePositive(maximumTensionQ, nameof(maximumTensionQ));
            if (maximumTensionQ <= 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maximumTensionQ),
                    "Maximum tension must leave room for an interior safe band.");
            }

            RequireInRange(initialTensionQ, 1, maximumTensionQ - 1, nameof(initialTensionQ));
            RequireInRange(lowTensionThresholdQ, 0, maximumTensionQ - 1, nameof(lowTensionThresholdQ));
            RequireInRange(highTensionThresholdQ, 1, maximumTensionQ, nameof(highTensionThresholdQ));
            if (lowTensionThresholdQ >= initialTensionQ ||
                highTensionThresholdQ <= initialTensionQ ||
                lowTensionThresholdQ >= highTensionThresholdQ)
            {
                throw new ArgumentException("Initial tension must be inside a non-empty safe band.");
            }

            RequirePositive(reelDistancePerTickQ, nameof(reelDistancePerTickQ));
            RequireNonNegative(releaseDistanceLossPerTickQ, nameof(releaseDistanceLossPerTickQ));
            RequireNonNegative(reelTensionGainPerTickQ, nameof(reelTensionGainPerTickQ));
            RequirePositive(releaseTensionRecoveryPerTickQ, nameof(releaseTensionRecoveryPerTickQ));
            RequirePositive(breakGraceTicks, nameof(breakGraceTicks));
            RequirePositive(slackGraceTicks, nameof(slackGraceTicks));
            RequirePositive(maximumFightTicks, nameof(maximumFightTicks));
            RequireNonNegative(maximumFishDistancePullPerTickQ, nameof(maximumFishDistancePullPerTickQ));
            RequireNonNegative(maximumFishTensionPressurePerTickQ, nameof(maximumFishTensionPressurePerTickQ));

            MaximumDistanceQ = maximumDistanceQ;
            InitialDistanceQ = initialDistanceQ;
            MaximumTensionQ = maximumTensionQ;
            InitialTensionQ = initialTensionQ;
            LowTensionThresholdQ = lowTensionThresholdQ;
            HighTensionThresholdQ = highTensionThresholdQ;
            ReelDistancePerTickQ = reelDistancePerTickQ;
            ReleaseDistanceLossPerTickQ = releaseDistanceLossPerTickQ;
            ReelTensionGainPerTickQ = reelTensionGainPerTickQ;
            ReleaseTensionRecoveryPerTickQ = releaseTensionRecoveryPerTickQ;
            BreakGraceTicks = breakGraceTicks;
            SlackGraceTicks = slackGraceTicks;
            MaximumFightTicks = maximumFightTicks;
            MaximumFishDistancePullPerTickQ = maximumFishDistancePullPerTickQ;
            MaximumFishTensionPressurePerTickQ = maximumFishTensionPressurePerTickQ;
        }

        public int MaximumDistanceQ { get; }
        public int InitialDistanceQ { get; }
        public int MaximumTensionQ { get; }
        public int InitialTensionQ { get; }
        public int LowTensionThresholdQ { get; }
        public int HighTensionThresholdQ { get; }
        public int ReelDistancePerTickQ { get; }
        public int ReleaseDistanceLossPerTickQ { get; }
        public int ReelTensionGainPerTickQ { get; }
        public int ReleaseTensionRecoveryPerTickQ { get; }
        public int BreakGraceTicks { get; }
        public int SlackGraceTicks { get; }
        public int MaximumFightTicks { get; }
        public int MaximumFishDistancePullPerTickQ { get; }
        public int MaximumFishTensionPressurePerTickQ { get; }

        private static void RequirePositive(int value, string parameterName)
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(parameterName);
            }
        }

        private static void RequireNonNegative(int value, string parameterName)
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(parameterName);
            }
        }

        private static void RequireInRange(int value, int minimum, int maximum, string parameterName)
        {
            if (value < minimum || value > maximum)
            {
                throw new ArgumentOutOfRangeException(parameterName);
            }
        }
    }
}

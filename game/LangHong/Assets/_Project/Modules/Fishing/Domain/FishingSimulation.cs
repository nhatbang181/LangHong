using System;

namespace LangHong.Fishing.Domain
{
    public sealed class FishingSimulation
    {
        private readonly FishingSimulationConfig config;

        public FishingSimulation(FishingSimulationConfig config)
        {
            this.config = config ?? throw new ArgumentNullException(nameof(config));
        }

        public FishingFightState Step(
            FishingFightState current,
            FishingFightInput input,
            FishPressureFrame fishPressure)
        {
            if (current.IsTerminal)
            {
                return current;
            }

            if (fishPressure.DistancePullQ > config.MaximumFishDistancePullPerTickQ ||
                fishPressure.TensionPressureQ > config.MaximumFishTensionPressurePerTickQ)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(fishPressure),
                    "Fish pressure exceeds the validated encounter budget.");
            }

            var distanceDelta = input.IsReeling
                ? -config.ReelDistancePerTickQ + fishPressure.DistancePullQ
                : config.ReleaseDistanceLossPerTickQ + fishPressure.DistancePullQ;
            var tensionDelta = input.IsReeling
                ? config.ReelTensionGainPerTickQ + fishPressure.TensionPressureQ
                : -config.ReleaseTensionRecoveryPerTickQ + fishPressure.TensionPressureQ;

            var nextDistance = ClampAdd(
                current.DistanceQ,
                distanceDelta,
                0,
                config.MaximumDistanceQ);
            var nextTension = ClampAdd(
                current.TensionQ,
                tensionDelta,
                0,
                config.MaximumTensionQ);
            var nextTick = checked(current.Tick + 1);

            if (nextDistance == 0)
            {
                return CreateTerminal(
                    nextTick,
                    nextDistance,
                    nextTension,
                    FishingFightOutcome.Caught);
            }

            var highTicks = nextTension >= config.HighTensionThresholdQ
                ? checked(current.ConsecutiveHighTensionTicks + 1)
                : 0;
            var slackTicks = nextTension <= config.LowTensionThresholdQ
                ? checked(current.ConsecutiveSlackTicks + 1)
                : 0;

            var outcome = FishingFightOutcome.Fighting;
            if (highTicks >= config.BreakGraceTicks)
            {
                outcome = FishingFightOutcome.LineBroken;
            }
            else if (slackTicks >= config.SlackGraceTicks)
            {
                outcome = FishingFightOutcome.HookLost;
            }
            else if (nextTick >= config.MaximumFightTicks)
            {
                outcome = FishingFightOutcome.TimedOut;
            }

            return new FishingFightState(
                nextTick,
                nextDistance,
                nextTension,
                highTicks,
                slackTicks,
                outcome);
        }

        private static FishingFightState CreateTerminal(
            int tick,
            int distanceQ,
            int tensionQ,
            FishingFightOutcome outcome)
        {
            return new FishingFightState(tick, distanceQ, tensionQ, 0, 0, outcome);
        }

        private static int ClampAdd(int value, int delta, int minimum, int maximum)
        {
            var candidate = (long)value + delta;
            return (int)Math.Max(minimum, Math.Min(maximum, candidate));
        }
    }
}

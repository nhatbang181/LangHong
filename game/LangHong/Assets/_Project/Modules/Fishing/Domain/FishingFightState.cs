namespace LangHong.Fishing.Domain
{
    public readonly struct FishingFightState
    {
        public FishingFightState(
            int tick,
            int distanceQ,
            int tensionQ,
            int consecutiveHighTensionTicks,
            int consecutiveSlackTicks,
            FishingFightOutcome outcome)
        {
            Tick = tick;
            DistanceQ = distanceQ;
            TensionQ = tensionQ;
            ConsecutiveHighTensionTicks = consecutiveHighTensionTicks;
            ConsecutiveSlackTicks = consecutiveSlackTicks;
            Outcome = outcome;
        }

        public int Tick { get; }
        public int DistanceQ { get; }
        public int TensionQ { get; }
        public int ConsecutiveHighTensionTicks { get; }
        public int ConsecutiveSlackTicks { get; }
        public FishingFightOutcome Outcome { get; }

        public bool IsTerminal => Outcome != FishingFightOutcome.Fighting;

        public static FishingFightState Create(FishingSimulationConfig config)
        {
            if (config == null)
            {
                throw new System.ArgumentNullException(nameof(config));
            }

            return new FishingFightState(
                0,
                config.InitialDistanceQ,
                config.InitialTensionQ,
                0,
                0,
                FishingFightOutcome.Fighting);
        }
    }
}

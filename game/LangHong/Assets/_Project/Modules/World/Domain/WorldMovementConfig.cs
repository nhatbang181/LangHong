using System;

namespace LangHong.World.Domain
{
    public readonly struct WorldMovementConfig
    {
        public WorldMovementConfig(
            int maximumStepPerTickQ,
            int minimumPositionXQ,
            int maximumPositionXQ,
            int minimumPositionYQ,
            int maximumPositionYQ)
        {
            if (maximumStepPerTickQ <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maximumStepPerTickQ));
            }

            if (minimumPositionXQ >= maximumPositionXQ)
            {
                throw new ArgumentException("World X bounds must have positive width.");
            }

            if (minimumPositionYQ >= maximumPositionYQ)
            {
                throw new ArgumentException("World Y bounds must have positive height.");
            }

            MaximumStepPerTickQ = maximumStepPerTickQ;
            MinimumPositionXQ = minimumPositionXQ;
            MaximumPositionXQ = maximumPositionXQ;
            MinimumPositionYQ = minimumPositionYQ;
            MaximumPositionYQ = maximumPositionYQ;
        }

        public int MaximumStepPerTickQ { get; }

        public int MinimumPositionXQ { get; }

        public int MaximumPositionXQ { get; }

        public int MinimumPositionYQ { get; }

        public int MaximumPositionYQ { get; }
    }
}

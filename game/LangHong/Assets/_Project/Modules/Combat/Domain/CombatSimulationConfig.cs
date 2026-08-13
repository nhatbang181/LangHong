using System;

namespace LangHong.Combat.Domain
{
    public readonly struct CombatSimulationConfig
    {
        public CombatSimulationConfig(int accelerationQ, int maximumSpeedQ, int passiveDecelerationQ)
        {
            if (accelerationQ <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(accelerationQ));
            }

            if (maximumSpeedQ <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(maximumSpeedQ));
            }

            if (passiveDecelerationQ < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(passiveDecelerationQ));
            }

            AccelerationQ = accelerationQ;
            MaximumSpeedQ = maximumSpeedQ;
            PassiveDecelerationQ = passiveDecelerationQ;
        }

        public int AccelerationQ { get; }

        public int MaximumSpeedQ { get; }

        public int PassiveDecelerationQ { get; }
    }
}

using System;

namespace LangHong.Combat.Domain
{
    public sealed class CombatSimulation
    {
        private const int FullInputMagnitude = short.MaxValue;
        private readonly CombatSimulationConfig config;

        public CombatSimulation(CombatSimulationConfig config)
        {
            this.config = config;
        }

        public CombatSnapshot Step(CombatSnapshot current, CombatInput firstInput, CombatInput secondInput)
        {
            var nextTick = current.Tick.Next();
            var first = StepCombatant(current.First, firstInput);
            var second = StepCombatant(current.Second, secondInput);
            return new CombatSnapshot(nextTick, first, second);
        }

        private CombatantState StepCombatant(CombatantState state, CombatInput input)
        {
            var velocityX = IntegrateVelocity(state.VelocityXQ, input.MoveHorizontal);
            var velocityY = IntegrateVelocity(state.VelocityYQ, input.MoveVertical);
            var positionX = SaturatingAdd(state.PositionXQ, velocityX);
            var positionY = SaturatingAdd(state.PositionYQ, velocityY);
            return state.MoveTo(positionX, positionY, velocityX, velocityY);
        }

        private int IntegrateVelocity(int currentVelocity, short inputAxis)
        {
            if (inputAxis == 0)
            {
                return MoveTowardsZero(currentVelocity, config.PassiveDecelerationQ);
            }

            var acceleration = ((long)inputAxis * config.AccelerationQ) / FullInputMagnitude;
            var candidate = currentVelocity + acceleration;
            return (int)Math.Max(-config.MaximumSpeedQ, Math.Min(config.MaximumSpeedQ, candidate));
        }

        private static int MoveTowardsZero(int value, int amount)
        {
            if (value > 0)
            {
                return Math.Max(0, value - amount);
            }

            if (value < 0)
            {
                return Math.Min(0, value + amount);
            }

            return 0;
        }

        private static int SaturatingAdd(int left, int right)
        {
            var sum = (long)left + right;
            return (int)Math.Max(int.MinValue, Math.Min(int.MaxValue, sum));
        }
    }
}

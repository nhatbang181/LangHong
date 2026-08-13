using LangHong.Combat.Contracts;
using LangHong.Combat.Domain;

namespace LangHong.Combat.Application
{
    public sealed class AdvanceCombatTickHandler
    {
        private readonly CombatSimulation simulation;

        public AdvanceCombatTickHandler(CombatSimulation simulation)
        {
            this.simulation = simulation;
        }

        public StateFrameV1 Handle(CombatSnapshot current, InputFrameV1 first, InputFrameV1 second)
        {
            var next = simulation.Step(current, ToDomain(first), ToDomain(second));
            return new StateFrameV1(
                next.Tick.Value,
                next.Checksum,
                ToContract(next.First),
                ToContract(next.Second));
        }

        private static CombatInput ToDomain(InputFrameV1 frame)
        {
            return new CombatInput(frame.MoveX, frame.MoveY, (CombatButtons)frame.Buttons);
        }

        private static EntityStateFrameV1 ToContract(CombatantState state)
        {
            return new EntityStateFrameV1(
                state.EntityId,
                state.PositionXQ,
                state.PositionYQ,
                state.VelocityXQ,
                state.VelocityYQ);
        }
    }
}

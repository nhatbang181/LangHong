using LangHong.World.Contracts;
using LangHong.World.Domain;

namespace LangHong.World.Application
{
    public sealed class AdvanceWorldTickHandler
    {
        private readonly WorldSimulation simulation;
        private readonly WorldTimeConfig timeConfig;

        public AdvanceWorldTickHandler(WorldSimulation simulation, WorldTimeConfig timeConfig)
        {
            this.simulation = simulation;
            this.timeConfig = timeConfig;
        }

        public WorldTickResult Handle(WorldSnapshot current, WorldInputFrameV1 input)
        {
            var next = simulation.Step(current, new WorldInput(input.MoveX, input.MoveY));
            var frame = new WorldStateFrameV1(
                next.Tick.Value,
                next.Actor.PositionXQ,
                next.Actor.PositionYQ,
                ToContract(next.Actor.Facing),
                next.Time.DayIndex,
                next.Time.MinuteOfDay,
                ToContract(timeConfig.ResolvePhase(next.Time.MinuteOfDay)));
            return new WorldTickResult(next, frame);
        }

        private static WorldFacingV1 ToContract(CardinalDirection facing)
        {
            switch (facing)
            {
                case CardinalDirection.South:
                    return WorldFacingV1.South;
                case CardinalDirection.West:
                    return WorldFacingV1.West;
                case CardinalDirection.East:
                    return WorldFacingV1.East;
                case CardinalDirection.North:
                    return WorldFacingV1.North;
                default:
                    throw new System.ArgumentOutOfRangeException(nameof(facing));
            }
        }

        private static WorldDayPhaseV1 ToContract(DayPhase phase)
        {
            switch (phase)
            {
                case DayPhase.Night:
                    return WorldDayPhaseV1.Night;
                case DayPhase.Dawn:
                    return WorldDayPhaseV1.Dawn;
                case DayPhase.Day:
                    return WorldDayPhaseV1.Day;
                case DayPhase.Dusk:
                    return WorldDayPhaseV1.Dusk;
                default:
                    throw new System.ArgumentOutOfRangeException(nameof(phase));
            }
        }
    }
}

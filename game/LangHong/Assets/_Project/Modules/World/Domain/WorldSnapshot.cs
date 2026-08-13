using LangHong.Foundation.DomainPrimitives;

namespace LangHong.World.Domain
{
    public readonly struct WorldSnapshot
    {
        public WorldSnapshot(SimulationTick tick, WorldActorState actor, WorldTimeState time)
        {
            Tick = tick;
            Actor = actor;
            Time = time;
        }

        public SimulationTick Tick { get; }

        public WorldActorState Actor { get; }

        public WorldTimeState Time { get; }
    }
}

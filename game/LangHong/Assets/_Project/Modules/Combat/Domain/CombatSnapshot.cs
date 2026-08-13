using LangHong.Foundation.DomainPrimitives;

namespace LangHong.Combat.Domain
{
    public readonly struct CombatSnapshot
    {
        public CombatSnapshot(SimulationTick tick, CombatantState first, CombatantState second)
        {
            Tick = tick;
            First = first;
            Second = second;
            Checksum = CombatStateChecksum.Calculate(tick, first, second);
        }

        public SimulationTick Tick { get; }

        public CombatantState First { get; }

        public CombatantState Second { get; }

        public uint Checksum { get; }
    }
}

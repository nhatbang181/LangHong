using LangHong.Foundation.DomainPrimitives;

namespace LangHong.Combat.Domain
{
    internal static class CombatStateChecksum
    {
        private const uint OffsetBasis = 2166136261U;
        private const uint Prime = 16777619U;

        public static uint Calculate(SimulationTick tick, CombatantState first, CombatantState second)
        {
            var hash = OffsetBasis;
            hash = Add(hash, tick.Value);
            hash = Add(hash, first);
            hash = Add(hash, second);
            return hash;
        }

        private static uint Add(uint hash, CombatantState state)
        {
            hash = Add(hash, state.EntityId);
            hash = Add(hash, unchecked((uint)state.PositionXQ));
            hash = Add(hash, unchecked((uint)state.PositionYQ));
            hash = Add(hash, unchecked((uint)state.VelocityXQ));
            return Add(hash, unchecked((uint)state.VelocityYQ));
        }

        private static uint Add(uint hash, uint value)
        {
            unchecked
            {
                hash = (hash ^ (value & 0xFFU)) * Prime;
                hash = (hash ^ ((value >> 8) & 0xFFU)) * Prime;
                hash = (hash ^ ((value >> 16) & 0xFFU)) * Prime;
                return (hash ^ ((value >> 24) & 0xFFU)) * Prime;
            }
        }
    }
}

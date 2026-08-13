namespace LangHong.Combat.Domain
{
    public readonly struct CombatantState
    {
        public CombatantState(ushort entityId, int positionXQ, int positionYQ, int velocityXQ, int velocityYQ)
        {
            EntityId = entityId;
            PositionXQ = positionXQ;
            PositionYQ = positionYQ;
            VelocityXQ = velocityXQ;
            VelocityYQ = velocityYQ;
        }

        public ushort EntityId { get; }

        public int PositionXQ { get; }

        public int PositionYQ { get; }

        public int VelocityXQ { get; }

        public int VelocityYQ { get; }

        public CombatantState MoveTo(int positionXQ, int positionYQ, int velocityXQ, int velocityYQ)
        {
            return new CombatantState(EntityId, positionXQ, positionYQ, velocityXQ, velocityYQ);
        }
    }
}

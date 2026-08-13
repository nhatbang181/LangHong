namespace LangHong.Combat.Contracts
{
    public readonly struct StateFrameV1
    {
        public const byte ProtocolVersion = 1;

        public StateFrameV1(uint tick, uint checksum, EntityStateFrameV1 first, EntityStateFrameV1 second)
        {
            Tick = tick;
            Checksum = checksum;
            First = first;
            Second = second;
        }

        public uint Tick { get; }

        public uint Checksum { get; }

        public EntityStateFrameV1 First { get; }

        public EntityStateFrameV1 Second { get; }
    }

    public readonly struct EntityStateFrameV1
    {
        public EntityStateFrameV1(
            ushort entityId,
            int positionXQ,
            int positionYQ,
            int velocityXQ,
            int velocityYQ)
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
    }
}

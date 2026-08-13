namespace LangHong.Combat.Contracts
{
    public readonly struct InputFrameV1
    {
        public const byte ProtocolVersion = 1;

        public InputFrameV1(
            uint tick,
            ushort sequence,
            short moveX,
            short moveY,
            short aimX,
            short aimY,
            ushort buttons)
        {
            Tick = tick;
            Sequence = sequence;
            MoveX = moveX;
            MoveY = moveY;
            AimX = aimX;
            AimY = aimY;
            Buttons = buttons;
        }

        public uint Tick { get; }

        public ushort Sequence { get; }

        public short MoveX { get; }

        public short MoveY { get; }

        public short AimX { get; }

        public short AimY { get; }

        public ushort Buttons { get; }
    }
}

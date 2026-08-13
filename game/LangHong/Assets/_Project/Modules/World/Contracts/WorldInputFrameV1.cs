namespace LangHong.World.Contracts
{
    public readonly struct WorldInputFrameV1
    {
        public WorldInputFrameV1(uint tick, uint sequence, short moveX, short moveY)
        {
            Tick = tick;
            Sequence = sequence;
            MoveX = moveX;
            MoveY = moveY;
        }

        public uint Tick { get; }

        public uint Sequence { get; }

        public short MoveX { get; }

        public short MoveY { get; }
    }
}

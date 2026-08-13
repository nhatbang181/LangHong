namespace LangHong.World.Domain
{
    public readonly struct WorldInput
    {
        public WorldInput(short moveHorizontal, short moveVertical)
        {
            MoveHorizontal = moveHorizontal;
            MoveVertical = moveVertical;
        }

        public short MoveHorizontal { get; }

        public short MoveVertical { get; }
    }
}

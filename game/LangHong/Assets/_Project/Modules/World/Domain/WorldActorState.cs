namespace LangHong.World.Domain
{
    public readonly struct WorldActorState
    {
        public WorldActorState(int positionXQ, int positionYQ, CardinalDirection facing)
        {
            PositionXQ = positionXQ;
            PositionYQ = positionYQ;
            Facing = facing;
        }

        public int PositionXQ { get; }

        public int PositionYQ { get; }

        public CardinalDirection Facing { get; }

        public WorldActorState MoveTo(int positionXQ, int positionYQ, CardinalDirection facing)
        {
            return new WorldActorState(positionXQ, positionYQ, facing);
        }
    }
}

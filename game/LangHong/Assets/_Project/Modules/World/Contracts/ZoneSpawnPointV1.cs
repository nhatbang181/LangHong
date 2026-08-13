namespace LangHong.World.Contracts
{
    public readonly struct ZoneSpawnPointV1
    {
        public ZoneSpawnPointV1(
            SpawnPointId spawnPointId,
            int positionXQ,
            int positionYQ,
            WorldFacingV1 facing)
        {
            SpawnPointId = spawnPointId;
            PositionXQ = positionXQ;
            PositionYQ = positionYQ;
            Facing = facing;
        }

        public SpawnPointId SpawnPointId { get; }

        public int PositionXQ { get; }

        public int PositionYQ { get; }

        public WorldFacingV1 Facing { get; }
    }
}

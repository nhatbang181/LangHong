namespace LangHong.World.Contracts
{
    public enum WorldFacingV1 : byte
    {
        South = 0,
        West = 1,
        East = 2,
        North = 3
    }

    public enum WorldDayPhaseV1 : byte
    {
        Night = 0,
        Dawn = 1,
        Day = 2,
        Dusk = 3
    }

    public readonly struct WorldStateFrameV1
    {
        public WorldStateFrameV1(
            uint tick,
            int positionXQ,
            int positionYQ,
            WorldFacingV1 facing,
            uint dayIndex,
            int minuteOfDay,
            WorldDayPhaseV1 dayPhase)
        {
            Tick = tick;
            PositionXQ = positionXQ;
            PositionYQ = positionYQ;
            Facing = facing;
            DayIndex = dayIndex;
            MinuteOfDay = minuteOfDay;
            DayPhase = dayPhase;
        }

        public uint Tick { get; }

        public int PositionXQ { get; }

        public int PositionYQ { get; }

        public WorldFacingV1 Facing { get; }

        public uint DayIndex { get; }

        public int MinuteOfDay { get; }

        public WorldDayPhaseV1 DayPhase { get; }
    }
}

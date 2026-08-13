using System;

namespace LangHong.World.Domain
{
    public readonly struct WorldTimeState
    {
        public WorldTimeState(uint dayIndex, int minuteOfDay, int ticksIntoMinute)
        {
            if (minuteOfDay < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(minuteOfDay));
            }

            if (ticksIntoMinute < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(ticksIntoMinute));
            }

            DayIndex = dayIndex;
            MinuteOfDay = minuteOfDay;
            TicksIntoMinute = ticksIntoMinute;
        }

        public uint DayIndex { get; }

        public int MinuteOfDay { get; }

        public int TicksIntoMinute { get; }
    }
}

using System;

namespace LangHong.World.Domain
{
    public readonly struct WorldTimeConfig
    {
        public WorldTimeConfig(
            int ticksPerGameMinute,
            int minutesPerDay,
            int dawnStartMinute,
            int dayStartMinute,
            int duskStartMinute,
            int nightStartMinute)
        {
            if (ticksPerGameMinute <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(ticksPerGameMinute));
            }

            if (minutesPerDay <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(minutesPerDay));
            }

            if (dawnStartMinute < 0 ||
                dawnStartMinute >= dayStartMinute ||
                dayStartMinute >= duskStartMinute ||
                duskStartMinute >= nightStartMinute ||
                nightStartMinute >= minutesPerDay)
            {
                throw new ArgumentException("Day phase boundaries must be ordered within the configured day.");
            }

            TicksPerGameMinute = ticksPerGameMinute;
            MinutesPerDay = minutesPerDay;
            DawnStartMinute = dawnStartMinute;
            DayStartMinute = dayStartMinute;
            DuskStartMinute = duskStartMinute;
            NightStartMinute = nightStartMinute;
        }

        public int TicksPerGameMinute { get; }

        public int MinutesPerDay { get; }

        public int DawnStartMinute { get; }

        public int DayStartMinute { get; }

        public int DuskStartMinute { get; }

        public int NightStartMinute { get; }

        public DayPhase ResolvePhase(int minuteOfDay)
        {
            if (minuteOfDay < 0 || minuteOfDay >= MinutesPerDay)
            {
                throw new ArgumentOutOfRangeException(nameof(minuteOfDay));
            }

            if (minuteOfDay < DawnStartMinute || minuteOfDay >= NightStartMinute)
            {
                return DayPhase.Night;
            }

            if (minuteOfDay < DayStartMinute)
            {
                return DayPhase.Dawn;
            }

            return minuteOfDay < DuskStartMinute ? DayPhase.Day : DayPhase.Dusk;
        }

        public void Validate(WorldTimeState state)
        {
            if (state.MinuteOfDay < 0 || state.MinuteOfDay >= MinutesPerDay)
            {
                throw new ArgumentOutOfRangeException(nameof(state), "MinuteOfDay is outside the configured day.");
            }

            if (state.TicksIntoMinute < 0 || state.TicksIntoMinute >= TicksPerGameMinute)
            {
                throw new ArgumentOutOfRangeException(nameof(state), "TicksIntoMinute is outside the configured minute.");
            }
        }
    }
}

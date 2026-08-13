using System;

namespace LangHong.World.Domain
{
    public sealed class WorldSimulation
    {
        private const int FullInputMagnitude = short.MaxValue;
        private readonly WorldMovementConfig movementConfig;
        private readonly WorldTimeConfig timeConfig;

        public WorldSimulation(WorldMovementConfig movementConfig, WorldTimeConfig timeConfig)
        {
            this.movementConfig = movementConfig;
            this.timeConfig = timeConfig;
        }

        public WorldSnapshot Step(WorldSnapshot current, WorldInput input)
        {
            timeConfig.Validate(current.Time);
            return new WorldSnapshot(
                current.Tick.Next(),
                StepActor(current.Actor, input),
                StepTime(current.Time));
        }

        private WorldActorState StepActor(WorldActorState current, WorldInput input)
        {
            var inputX = (int)input.MoveHorizontal;
            var inputY = (int)input.MoveVertical;
            var squaredMagnitude = ((long)inputX * inputX) + ((long)inputY * inputY);
            var magnitude = IntegerSquareRoot(squaredMagnitude);
            var divisor = Math.Max(FullInputMagnitude, magnitude);
            var deltaX = divisor == 0 ? 0 : (int)(((long)inputX * movementConfig.MaximumStepPerTickQ) / divisor);
            var deltaY = divisor == 0 ? 0 : (int)(((long)inputY * movementConfig.MaximumStepPerTickQ) / divisor);

            var positionX = ClampAdd(
                current.PositionXQ,
                deltaX,
                movementConfig.MinimumPositionXQ,
                movementConfig.MaximumPositionXQ);
            var positionY = ClampAdd(
                current.PositionYQ,
                deltaY,
                movementConfig.MinimumPositionYQ,
                movementConfig.MaximumPositionYQ);
            var facing = ResolveFacing(current.Facing, inputX, inputY);
            return current.MoveTo(positionX, positionY, facing);
        }

        private WorldTimeState StepTime(WorldTimeState current)
        {
            var ticksIntoMinute = current.TicksIntoMinute + 1;
            if (ticksIntoMinute < timeConfig.TicksPerGameMinute)
            {
                return new WorldTimeState(current.DayIndex, current.MinuteOfDay, ticksIntoMinute);
            }

            var minuteOfDay = current.MinuteOfDay + 1;
            var dayIndex = current.DayIndex;
            if (minuteOfDay >= timeConfig.MinutesPerDay)
            {
                minuteOfDay = 0;
                dayIndex = unchecked(dayIndex + 1U);
            }

            return new WorldTimeState(dayIndex, minuteOfDay, 0);
        }

        private static CardinalDirection ResolveFacing(
            CardinalDirection current,
            int inputX,
            int inputY)
        {
            if (inputX == 0 && inputY == 0)
            {
                return current;
            }

            if (Math.Abs(inputX) > Math.Abs(inputY))
            {
                return inputX < 0 ? CardinalDirection.West : CardinalDirection.East;
            }

            return inputY < 0 ? CardinalDirection.South : CardinalDirection.North;
        }

        private static int ClampAdd(int value, int delta, int minimum, int maximum)
        {
            var candidate = (long)value + delta;
            return (int)Math.Max(minimum, Math.Min(maximum, candidate));
        }

        private static int IntegerSquareRoot(long value)
        {
            if (value <= 0)
            {
                return 0;
            }

            long result = 0;
            long bit = 1L << 30;
            while (bit > value)
            {
                bit >>= 2;
            }

            while (bit != 0)
            {
                if (value >= result + bit)
                {
                    value -= result + bit;
                    result = (result >> 1) + bit;
                }
                else
                {
                    result >>= 1;
                }

                bit >>= 2;
            }

            return (int)result;
        }
    }
}

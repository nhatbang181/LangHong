using LangHong.Foundation.DomainPrimitives;
using LangHong.World.Domain;
using NUnit.Framework;

namespace LangHong.World.Tests
{
    public sealed class WorldSimulationTests
    {
        private static readonly WorldMovementConfig Movement = new WorldMovementConfig(
            maximumStepPerTickQ: 100,
            minimumPositionXQ: -1000,
            maximumPositionXQ: 1000,
            minimumPositionYQ: -1000,
            maximumPositionYQ: 1000);

        private static readonly WorldTimeConfig Time = new WorldTimeConfig(
            ticksPerGameMinute: 2,
            minutesPerDay: 24,
            dawnStartMinute: 4,
            dayStartMinute: 6,
            duskStartMinute: 18,
            nightStartMinute: 20);

        [Test]
        public void SameInputSequenceProducesSameWorldState()
        {
            var first = RunSequence();
            var second = RunSequence();

            Assert.That(first.Tick, Is.EqualTo(second.Tick));
            Assert.That(first.Actor.PositionXQ, Is.EqualTo(second.Actor.PositionXQ));
            Assert.That(first.Actor.PositionYQ, Is.EqualTo(second.Actor.PositionYQ));
            Assert.That(first.Time.DayIndex, Is.EqualTo(second.Time.DayIndex));
            Assert.That(first.Time.MinuteOfDay, Is.EqualTo(second.Time.MinuteOfDay));
        }

        [Test]
        public void DiagonalInputDoesNotExceedMaximumStep()
        {
            var simulation = new WorldSimulation(Movement, Time);
            var next = simulation.Step(CreateInitial(), new WorldInput(short.MaxValue, short.MaxValue));
            var squaredDistance = ((long)next.Actor.PositionXQ * next.Actor.PositionXQ) +
                                  ((long)next.Actor.PositionYQ * next.Actor.PositionYQ);

            Assert.That(squaredDistance, Is.LessThanOrEqualTo(100L * 100L));
        }

        [Test]
        public void PositionIsClampedToConfiguredBounds()
        {
            var simulation = new WorldSimulation(Movement, Time);
            var state = new WorldSnapshot(
                new SimulationTick(0),
                new WorldActorState(995, 0, CardinalDirection.South),
                new WorldTimeState(0, 0, 0));

            var next = simulation.Step(state, new WorldInput(short.MaxValue, 0));

            Assert.That(next.Actor.PositionXQ, Is.EqualTo(1000));
        }

        [Test]
        public void ClockWrapsAtMidnightAndResolvesDayPhases()
        {
            var simulation = new WorldSimulation(Movement, Time);
            var state = new WorldSnapshot(
                new SimulationTick(0),
                new WorldActorState(0, 0, CardinalDirection.South),
                new WorldTimeState(3, 23, 1));

            var next = simulation.Step(state, new WorldInput(0, 0));

            Assert.That(next.Time.DayIndex, Is.EqualTo(4));
            Assert.That(next.Time.MinuteOfDay, Is.Zero);
            Assert.That(Time.ResolvePhase(0), Is.EqualTo(DayPhase.Night));
            Assert.That(Time.ResolvePhase(4), Is.EqualTo(DayPhase.Dawn));
            Assert.That(Time.ResolvePhase(6), Is.EqualTo(DayPhase.Day));
            Assert.That(Time.ResolvePhase(18), Is.EqualTo(DayPhase.Dusk));
        }

        private static WorldSnapshot RunSequence()
        {
            var simulation = new WorldSimulation(Movement, Time);
            var state = CreateInitial();
            for (var index = 0; index < 100; index++)
            {
                state = simulation.Step(
                    state,
                    new WorldInput(index < 50 ? short.MaxValue : (short)0, short.MaxValue));
            }

            return state;
        }

        private static WorldSnapshot CreateInitial()
        {
            return new WorldSnapshot(
                new SimulationTick(0),
                new WorldActorState(0, 0, CardinalDirection.South),
                new WorldTimeState(0, 0, 0));
        }
    }
}

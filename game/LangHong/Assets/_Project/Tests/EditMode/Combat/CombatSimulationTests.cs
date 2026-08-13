using LangHong.Combat.Domain;
using LangHong.Foundation.DomainPrimitives;
using NUnit.Framework;

namespace LangHong.Combat.Domain.Tests
{
    public sealed class CombatSimulationTests
    {
        private static readonly CombatSimulationConfig Config = new CombatSimulationConfig(
            accelerationQ: 160,
            maximumSpeedQ: 960,
            passiveDecelerationQ: 80);

        [Test]
        public void SameInitialStateAndInputSequenceProducesSameChecksum()
        {
            var firstRun = RunSequence();
            var secondRun = RunSequence();

            Assert.That(firstRun.Tick, Is.EqualTo(secondRun.Tick));
            Assert.That(firstRun.Checksum, Is.EqualTo(secondRun.Checksum));
            Assert.That(firstRun.First.PositionXQ, Is.EqualTo(secondRun.First.PositionXQ));
            Assert.That(firstRun.Second.PositionXQ, Is.EqualTo(secondRun.Second.PositionXQ));
        }

        [Test]
        public void OppositeInputsProduceMirroredHorizontalMovement()
        {
            var simulation = new CombatSimulation(Config);
            var initial = CreateInitialSnapshot();

            var next = simulation.Step(
                initial,
                new CombatInput(short.MaxValue, 0, CombatButtons.None),
                new CombatInput(short.MinValue + 1, 0, CombatButtons.None));

            Assert.That(next.First.PositionXQ, Is.EqualTo(-next.Second.PositionXQ));
            Assert.That(next.First.VelocityXQ, Is.EqualTo(-next.Second.VelocityXQ));
        }

        [Test]
        public void InvalidConfigIsRejectedBeforeSimulationStarts()
        {
            Assert.Throws<System.ArgumentOutOfRangeException>(
                () => new CombatSimulationConfig(0, 960, 80));
        }

        private static CombatSnapshot RunSequence()
        {
            var simulation = new CombatSimulation(Config);
            var snapshot = CreateInitialSnapshot();
            for (var index = 0; index < 120; index++)
            {
                var firstAxis = index < 60 ? short.MaxValue : (short)0;
                var secondAxis = index % 4 < 2 ? (short)(short.MinValue + 1) : short.MaxValue;
                snapshot = simulation.Step(
                    snapshot,
                    new CombatInput(firstAxis, 0, CombatButtons.None),
                    new CombatInput(secondAxis, 0, CombatButtons.None));
            }

            return snapshot;
        }

        private static CombatSnapshot CreateInitialSnapshot()
        {
            return new CombatSnapshot(
                new SimulationTick(0),
                new CombatantState(1, 0, 0, 0, 0),
                new CombatantState(2, 0, 0, 0, 0));
        }
    }
}

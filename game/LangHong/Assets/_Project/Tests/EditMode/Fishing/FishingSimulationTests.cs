using LangHong.Fishing.Domain;
using NUnit.Framework;

namespace LangHong.Fishing.Tests
{
    public sealed class FishingSimulationTests
    {
        private static readonly FishingSimulationConfig Config = new FishingSimulationConfig(
            maximumDistanceQ: 100,
            initialDistanceQ: 30,
            maximumTensionQ: 100,
            initialTensionQ: 50,
            lowTensionThresholdQ: 20,
            highTensionThresholdQ: 80,
            reelDistancePerTickQ: 10,
            releaseDistanceLossPerTickQ: 2,
            reelTensionGainPerTickQ: 10,
            releaseTensionRecoveryPerTickQ: 20,
            breakGraceTicks: 2,
            slackGraceTicks: 2,
            maximumFightTicks: 20,
            maximumFishDistancePullPerTickQ: 10,
            maximumFishTensionPressurePerTickQ: 20);

        [Test]
        public void SameTraceProducesSameOutcome()
        {
            var first = RunTrace();
            var second = RunTrace();

            Assert.That(first.Tick, Is.EqualTo(second.Tick));
            Assert.That(first.DistanceQ, Is.EqualTo(second.DistanceQ));
            Assert.That(first.TensionQ, Is.EqualTo(second.TensionQ));
            Assert.That(first.Outcome, Is.EqualTo(second.Outcome));
        }

        [Test]
        public void ReelingInSafeBandCatchesFish()
        {
            var simulation = new FishingSimulation(Config);
            var state = FishingFightState.Create(Config);

            state = simulation.Step(state, new FishingFightInput(true), new FishPressureFrame(0, 0));
            state = simulation.Step(state, new FishingFightInput(false), new FishPressureFrame(0, 0));
            state = simulation.Step(state, new FishingFightInput(true), new FishPressureFrame(0, 0));
            state = simulation.Step(state, new FishingFightInput(true), new FishPressureFrame(0, 0));
            state = simulation.Step(state, new FishingFightInput(true), new FishPressureFrame(0, 0));

            Assert.That(state.Outcome, Is.EqualTo(FishingFightOutcome.Caught));
        }

        [Test]
        public void SustainedHighTensionBreaksLineAfterConfiguredGrace()
        {
            var simulation = new FishingSimulation(Config);
            var state = FishingFightState.Create(Config);

            state = simulation.Step(state, new FishingFightInput(true), new FishPressureFrame(10, 20));
            Assert.That(state.Outcome, Is.EqualTo(FishingFightOutcome.Fighting));
            state = simulation.Step(state, new FishingFightInput(true), new FishPressureFrame(10, 20));

            Assert.That(state.Outcome, Is.EqualTo(FishingFightOutcome.LineBroken));
        }

        [Test]
        public void SustainedSlackLosesHookAfterConfiguredGrace()
        {
            var simulation = new FishingSimulation(Config);
            var state = FishingFightState.Create(Config);

            state = simulation.Step(state, new FishingFightInput(false), new FishPressureFrame(0, 0));
            state = simulation.Step(state, new FishingFightInput(false), new FishPressureFrame(0, 0));
            Assert.That(state.Outcome, Is.EqualTo(FishingFightOutcome.Fighting));
            state = simulation.Step(state, new FishingFightInput(false), new FishPressureFrame(0, 0));

            Assert.That(state.Outcome, Is.EqualTo(FishingFightOutcome.HookLost));
        }

        [Test]
        public void ReturningToSafeBandResetsDangerGrace()
        {
            var simulation = new FishingSimulation(Config);
            var state = FishingFightState.Create(Config);

            state = simulation.Step(state, new FishingFightInput(true), new FishPressureFrame(10, 20));
            Assert.That(state.ConsecutiveHighTensionTicks, Is.EqualTo(1));
            state = simulation.Step(state, new FishingFightInput(false), new FishPressureFrame(0, 0));

            Assert.That(state.ConsecutiveHighTensionTicks, Is.Zero);
            Assert.That(state.Outcome, Is.EqualTo(FishingFightOutcome.Fighting));
        }

        private static FishingFightState RunTrace()
        {
            var simulation = new FishingSimulation(Config);
            var state = FishingFightState.Create(Config);
            var inputs = new[] { true, false, true, true, false, true };
            for (var index = 0; index < inputs.Length && !state.IsTerminal; index++)
            {
                state = simulation.Step(
                    state,
                    new FishingFightInput(inputs[index]),
                    new FishPressureFrame(index % 2, index % 3));
            }

            return state;
        }
    }
}

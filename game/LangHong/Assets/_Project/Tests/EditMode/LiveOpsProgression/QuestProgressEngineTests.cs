using LangHong.LiveOpsProgression.Domain;
using NUnit.Framework;

namespace LangHong.LiveOpsProgression.Tests
{
    public sealed class QuestProgressEngineTests
    {
        private static readonly ProgressMetricId HarvestMetric = new ProgressMetricId("farm.crop.harvested");
        private static readonly ProgressMetricId CatchMetric = new ProgressMetricId("fishing.fish.caught");
        private static readonly ProgressSubjectId Greens = new ProgressSubjectId("crop.test.greens");

        private static readonly QuestDefinition Definition = new QuestDefinition(
            new QuestDefinitionId("quest.test.market_request"),
            1,
            new[]
            {
                new QuestObjectiveDefinition(
                    new QuestObjectiveId("objective.harvest.greens"),
                    HarvestMetric,
                    3,
                    true,
                    Greens),
                new QuestObjectiveDefinition(
                    new QuestObjectiveId("objective.catch.any"),
                    CatchMetric,
                    1)
            });

        private static readonly QuestProgressEngine Engine = new QuestProgressEngine();

        [Test]
        public void MatchingSignalsCapTargetsAndCompleteAllObjectives()
        {
            var state = QuestProgressState.Activate(Definition);

            state = Apply(state, Signal("event.harvest", HarvestMetric, 10, true, Greens));
            state = Apply(state, Signal("event.catch", CatchMetric, 1));

            Assert.That(state.GetObjectiveAmount(0), Is.EqualTo(3));
            Assert.That(state.GetObjectiveAmount(1), Is.EqualTo(1));
            Assert.That(state.Status, Is.EqualTo(QuestProgressStatus.Completed));
        }

        [Test]
        public void SubjectFilterRejectsDifferentCrop()
        {
            var state = QuestProgressState.Activate(Definition);
            var otherCrop = new ProgressSubjectId("crop.test.other");

            var next = Apply(state, Signal("event.other", HarvestMetric, 1, true, otherCrop));

            Assert.That(next, Is.SameAs(state));
            Assert.That(next.GetObjectiveAmount(0), Is.Zero);
        }

        [Test]
        public void ClaimedQuestIgnoresFurtherProgress()
        {
            var state = QuestProgressState.Activate(Definition);
            state = Apply(state, Signal("event.harvest", HarvestMetric, 3, true, Greens));
            state = Apply(state, Signal("event.catch", CatchMetric, 1));
            var claimed = Engine.MarkClaimed(Definition, state);

            Assert.That(claimed.IsSuccess, Is.True);
            var after = Apply(
                claimed.Value,
                Signal("event.after_claim", HarvestMetric, 1, true, Greens));

            Assert.That(after, Is.SameAs(claimed.Value));
            Assert.That(after.Status, Is.EqualTo(QuestProgressStatus.Claimed));
        }

        private static QuestProgressState Apply(
            QuestProgressState state,
            ObjectiveProgressSignal signal)
        {
            var result = Engine.Apply(Definition, state, signal);
            Assert.That(result.IsSuccess, Is.True);
            return result.Value;
        }

        private static ObjectiveProgressSignal Signal(
            string id,
            ProgressMetricId metric,
            long amount,
            bool hasSubject = false,
            ProgressSubjectId subject = default)
        {
            return new ObjectiveProgressSignal(
                new ProgressSignalId(id),
                metric,
                amount,
                hasSubject,
                subject);
        }
    }
}

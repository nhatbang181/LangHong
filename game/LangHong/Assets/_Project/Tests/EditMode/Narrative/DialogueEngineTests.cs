using System;
using LangHong.Narrative.Domain;
using NUnit.Framework;

namespace LangHong.Narrative.Tests
{
    public sealed class DialogueEngineTests
    {
        private static readonly DialogueNodeId StartNode = new DialogueNodeId("node.test.start");
        private static readonly DialogueNodeId FinishNode = new DialogueNodeId("node.test.finish");
        private static readonly NarrativeFactId FarmSelected = new NarrativeFactId("story.path.farm.selected");
        private static readonly NarrativeFactId AlreadyMet = new NarrativeFactId("story.npc.may.met");
        private static readonly DialogueChoiceId ContinueChoice = new DialogueChoiceId("choice.test.continue");
        private static readonly DialogueChoiceId FinishChoice = new DialogueChoiceId("choice.test.finish");
        private static readonly NarrativeOutcomeId RememberOutcome = new NarrativeOutcomeId("outcome.story.remember_arrival");

        private static readonly DialogueGraph Graph = CreateGraph();
        private static readonly DialogueEngine Engine = new DialogueEngine(new DialogueGraphValidator());

        [Test]
        public void RequiredAndForbiddenFactsControlChoiceAvailability()
        {
            var start = Engine.Start(Graph).Value;

            var unavailable = Engine.GetAvailableChoices(Graph, start, NarrativeFactSet.Empty);
            var available = Engine.GetAvailableChoices(
                Graph,
                start,
                new NarrativeFactSet(new[] { FarmSelected }));
            var forbidden = Engine.GetAvailableChoices(
                Graph,
                start,
                new NarrativeFactSet(new[] { FarmSelected, AlreadyMet }));

            Assert.That(unavailable.IsSuccess, Is.True);
            Assert.That(unavailable.Value, Is.Empty);
            Assert.That(available.Value, Has.Length.EqualTo(1));
            Assert.That(available.Value[0].Id, Is.EqualTo(ContinueChoice));
            Assert.That(forbidden.Value, Is.Empty);
        }

        [Test]
        public void ChoiceTransitionsDeterministicallyAndReturnsTypedOutcomes()
        {
            var facts = new NarrativeFactSet(new[] { FarmSelected });
            var start = Engine.Start(Graph).Value;

            var first = Engine.SelectChoice(Graph, start, facts, ContinueChoice);
            var replay = Engine.SelectChoice(Graph, start, facts, ContinueChoice);

            Assert.That(first.IsSuccess, Is.True);
            Assert.That(first.Value.State.CurrentNodeId, Is.EqualTo(FinishNode));
            Assert.That(first.Value.State.Revision, Is.EqualTo(1));
            Assert.That(first.Value.State.Status, Is.EqualTo(DialogueSessionStatus.Active));
            Assert.That(first.Value.OutcomeCount, Is.EqualTo(1));
            Assert.That(first.Value.GetOutcome(0), Is.EqualTo(RememberOutcome));
            Assert.That(replay.Value.State.CurrentNodeId, Is.EqualTo(first.Value.State.CurrentNodeId));
            Assert.That(replay.Value.State.Revision, Is.EqualTo(first.Value.State.Revision));
            Assert.That(replay.Value.GetOutcome(0), Is.EqualTo(first.Value.GetOutcome(0)));
        }

        [Test]
        public void UnavailableChoiceFailsWithoutMutatingSession()
        {
            var start = Engine.Start(Graph).Value;

            var result = Engine.SelectChoice(
                Graph,
                start,
                NarrativeFactSet.Empty,
                ContinueChoice);

            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.ErrorCode, Is.EqualTo("narrative.choice.condition_not_met"));
            Assert.That(start.Revision, Is.Zero);
            Assert.That(start.CurrentNodeId, Is.EqualTo(StartNode));
        }

        [Test]
        public void TerminalChoiceCompletesSession()
        {
            var facts = new NarrativeFactSet(new[] { FarmSelected });
            var start = Engine.Start(Graph).Value;
            var atFinish = Engine.SelectChoice(Graph, start, facts, ContinueChoice).Value.State;

            var result = Engine.SelectChoice(Graph, atFinish, facts, FinishChoice);

            Assert.That(result.IsSuccess, Is.True);
            Assert.That(result.Value.State.Status, Is.EqualTo(DialogueSessionStatus.Completed));
            Assert.That(result.Value.State.Revision, Is.EqualTo(2));
        }

        [Test]
        public void ValidatorRejectsMissingReferenceAndCycle()
        {
            var missing = new DialogueGraph(
                new DialogueGraphId("dialogue.test.missing"),
                1,
                StartNode,
                new[]
                {
                    Node(StartNode, NonTerminal("choice.test.missing", new DialogueNodeId("node.test.absent")))
                });
            var cycle = new DialogueGraph(
                new DialogueGraphId("dialogue.test.cycle"),
                1,
                StartNode,
                new[]
                {
                    Node(StartNode, NonTerminal("choice.test.to_finish", FinishNode)),
                    Node(
                        FinishNode,
                        NonTerminal("choice.test.to_start", StartNode),
                        Terminal("choice.test.exit"))
                });
            var validator = new DialogueGraphValidator();

            Assert.That(validator.Validate(missing).ErrorCode, Is.EqualTo("narrative.graph.next_node_missing"));
            Assert.That(validator.Validate(cycle).ErrorCode, Is.EqualTo("narrative.graph.cycle_detected"));
        }

        private static DialogueGraph CreateGraph()
        {
            return new DialogueGraph(
                new DialogueGraphId("dialogue.test.arrival"),
                1,
                StartNode,
                new[]
                {
                    Node(
                        StartNode,
                        new DialogueChoice(
                            ContinueChoice,
                            Key("narrative.test.continue"),
                            false,
                            FinishNode,
                            new[] { FarmSelected },
                            new[] { AlreadyMet },
                            new[] { RememberOutcome })),
                    Node(FinishNode, Terminal(FinishChoice.Value))
                });
        }

        private static DialogueNode Node(DialogueNodeId id, params DialogueChoice[] choices)
        {
            return new DialogueNode(
                id,
                new NarrativeSpeakerId("npc.test.may"),
                Key($"narrative.test.{id.Value}"),
                choices);
        }

        private static DialogueChoice NonTerminal(string id, DialogueNodeId nextNode)
        {
            return new DialogueChoice(
                new DialogueChoiceId(id),
                Key($"narrative.test.{id}"),
                false,
                nextNode,
                Array.Empty<NarrativeFactId>(),
                Array.Empty<NarrativeFactId>(),
                Array.Empty<NarrativeOutcomeId>());
        }

        private static DialogueChoice Terminal(string id)
        {
            return new DialogueChoice(
                new DialogueChoiceId(id),
                Key($"narrative.test.{id}"),
                true,
                default,
                Array.Empty<NarrativeFactId>(),
                Array.Empty<NarrativeFactId>(),
                Array.Empty<NarrativeOutcomeId>());
        }

        private static NarrativeLocalizationKey Key(string value)
        {
            return new NarrativeLocalizationKey(value);
        }
    }
}

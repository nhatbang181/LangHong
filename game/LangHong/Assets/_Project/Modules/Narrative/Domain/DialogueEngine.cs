using System;
using LangHong.Foundation.DomainPrimitives;

namespace LangHong.Narrative.Domain
{
    public sealed class DialogueEngine
    {
        private readonly DialogueGraphValidator validator;

        public DialogueEngine(DialogueGraphValidator validator)
        {
            this.validator = validator ?? throw new ArgumentNullException(nameof(validator));
        }

        public Result<DialogueSessionState> Start(DialogueGraph graph)
        {
            if (graph == null)
            {
                throw new ArgumentNullException(nameof(graph));
            }

            var validation = validator.Validate(graph);
            if (validation.IsFailure)
            {
                return Result<DialogueSessionState>.Failure(validation.ErrorCode);
            }

            return Result<DialogueSessionState>.Success(new DialogueSessionState(
                graph.Id,
                graph.Version,
                graph.StartNodeId,
                0,
                DialogueSessionStatus.Active));
        }

        public Result<DialogueChoice[]> GetAvailableChoices(
            DialogueGraph graph,
            DialogueSessionState state,
            NarrativeFactSet facts)
        {
            var stateValidation = ValidateState(graph, state, facts);
            if (stateValidation.IsFailure)
            {
                return Result<DialogueChoice[]>.Failure(stateValidation.ErrorCode);
            }

            if (state.Status != DialogueSessionStatus.Active)
            {
                return Result<DialogueChoice[]>.Failure("narrative.session.completed");
            }

            graph.TryGetNode(state.CurrentNodeId, out var node);
            var availableCount = 0;
            for (var index = 0; index < node.ChoiceCount; index++)
            {
                if (node.GetChoice(index).IsAvailable(facts))
                {
                    availableCount++;
                }
            }

            var available = new DialogueChoice[availableCount];
            var destination = 0;
            for (var index = 0; index < node.ChoiceCount; index++)
            {
                var choice = node.GetChoice(index);
                if (choice.IsAvailable(facts))
                {
                    available[destination++] = choice;
                }
            }

            return Result<DialogueChoice[]>.Success(available);
        }

        public Result<DialogueTransition> SelectChoice(
            DialogueGraph graph,
            DialogueSessionState state,
            NarrativeFactSet facts,
            DialogueChoiceId choiceId)
        {
            var stateValidation = ValidateState(graph, state, facts);
            if (stateValidation.IsFailure)
            {
                return Result<DialogueTransition>.Failure(stateValidation.ErrorCode);
            }

            if (state.Status != DialogueSessionStatus.Active)
            {
                return Result<DialogueTransition>.Failure("narrative.session.completed");
            }

            graph.TryGetNode(state.CurrentNodeId, out var node);
            if (!node.TryGetChoice(choiceId, out var choice))
            {
                return Result<DialogueTransition>.Failure("narrative.choice.not_in_current_node");
            }

            if (!choice.IsAvailable(facts))
            {
                return Result<DialogueTransition>.Failure("narrative.choice.condition_not_met");
            }

            var nextState = new DialogueSessionState(
                state.GraphId,
                state.GraphVersion,
                choice.IsTerminal ? state.CurrentNodeId : choice.NextNodeId,
                checked(state.Revision + 1),
                choice.IsTerminal ? DialogueSessionStatus.Completed : DialogueSessionStatus.Active);

            return Result<DialogueTransition>.Success(new DialogueTransition(
                nextState,
                choice.CopyOutcomes()));
        }

        private static Result<bool> ValidateState(
            DialogueGraph graph,
            DialogueSessionState state,
            NarrativeFactSet facts)
        {
            if (graph == null)
            {
                throw new ArgumentNullException(nameof(graph));
            }

            if (state == null)
            {
                throw new ArgumentNullException(nameof(state));
            }

            if (facts == null)
            {
                throw new ArgumentNullException(nameof(facts));
            }

            if (!state.GraphId.Equals(graph.Id) || state.GraphVersion != graph.Version)
            {
                return Result<bool>.Failure("narrative.session.graph_mismatch");
            }

            return graph.TryGetNode(state.CurrentNodeId, out _)
                ? Result<bool>.Success(true)
                : Result<bool>.Failure("narrative.session.current_node_missing");
        }
    }
}

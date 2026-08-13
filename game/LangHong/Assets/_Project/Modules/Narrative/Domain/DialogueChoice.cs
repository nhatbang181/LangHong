using System;
using System.Collections.Generic;

namespace LangHong.Narrative.Domain
{
    public sealed class DialogueChoice
    {
        private readonly NarrativeFactId[] requiredFacts;
        private readonly NarrativeFactId[] forbiddenFacts;
        private readonly NarrativeOutcomeId[] outcomes;

        public DialogueChoice(
            DialogueChoiceId id,
            NarrativeLocalizationKey textKey,
            bool terminal,
            DialogueNodeId nextNodeId,
            IReadOnlyList<NarrativeFactId> requiredFacts,
            IReadOnlyList<NarrativeFactId> forbiddenFacts,
            IReadOnlyList<NarrativeOutcomeId> outcomes)
        {
            if (string.IsNullOrWhiteSpace(id.Value))
            {
                throw new ArgumentException("Dialogue choice ID cannot be empty.", nameof(id));
            }

            if (string.IsNullOrWhiteSpace(textKey.Value))
            {
                throw new ArgumentException("Dialogue choice text key cannot be empty.", nameof(textKey));
            }

            if (terminal == !string.IsNullOrWhiteSpace(nextNodeId.Value))
            {
                throw new ArgumentException(
                    "A terminal choice cannot have a next node; a non-terminal choice requires one.",
                    nameof(nextNodeId));
            }

            this.requiredFacts = CopyUniqueFacts(requiredFacts, nameof(requiredFacts));
            this.forbiddenFacts = CopyUniqueFacts(forbiddenFacts, nameof(forbiddenFacts));
            this.outcomes = CopyUniqueOutcomes(outcomes);
            for (var requiredIndex = 0; requiredIndex < this.requiredFacts.Length; requiredIndex++)
            {
                for (var forbiddenIndex = 0; forbiddenIndex < this.forbiddenFacts.Length; forbiddenIndex++)
                {
                    if (this.requiredFacts[requiredIndex].Equals(this.forbiddenFacts[forbiddenIndex]))
                    {
                        throw new ArgumentException(
                            "A fact cannot be both required and forbidden for one choice.",
                            nameof(forbiddenFacts));
                    }
                }
            }

            Id = id;
            TextKey = textKey;
            IsTerminal = terminal;
            NextNodeId = nextNodeId;
        }

        public DialogueChoiceId Id { get; }
        public NarrativeLocalizationKey TextKey { get; }
        public bool IsTerminal { get; }
        public DialogueNodeId NextNodeId { get; }
        public int OutcomeCount => outcomes.Length;

        public NarrativeOutcomeId GetOutcome(int index)
        {
            return outcomes[index];
        }

        public bool IsAvailable(NarrativeFactSet facts)
        {
            if (facts == null)
            {
                throw new ArgumentNullException(nameof(facts));
            }

            for (var index = 0; index < requiredFacts.Length; index++)
            {
                if (!facts.Contains(requiredFacts[index]))
                {
                    return false;
                }
            }

            for (var index = 0; index < forbiddenFacts.Length; index++)
            {
                if (facts.Contains(forbiddenFacts[index]))
                {
                    return false;
                }
            }

            return true;
        }

        public NarrativeOutcomeId[] CopyOutcomes()
        {
            var copy = new NarrativeOutcomeId[outcomes.Length];
            Array.Copy(outcomes, copy, outcomes.Length);
            return copy;
        }

        private static NarrativeFactId[] CopyUniqueFacts(
            IReadOnlyList<NarrativeFactId> source,
            string parameterName)
        {
            if (source == null)
            {
                throw new ArgumentNullException(parameterName);
            }

            var copy = new NarrativeFactId[source.Count];
            for (var index = 0; index < source.Count; index++)
            {
                var fact = source[index];
                if (string.IsNullOrWhiteSpace(fact.Value))
                {
                    throw new ArgumentException("Narrative fact ID cannot be empty.", parameterName);
                }

                for (var existingIndex = 0; existingIndex < index; existingIndex++)
                {
                    if (copy[existingIndex].Equals(fact))
                    {
                        throw new ArgumentException("Narrative facts must be unique.", parameterName);
                    }
                }

                copy[index] = fact;
            }

            return copy;
        }

        private static NarrativeOutcomeId[] CopyUniqueOutcomes(IReadOnlyList<NarrativeOutcomeId> source)
        {
            if (source == null)
            {
                throw new ArgumentNullException(nameof(source));
            }

            var copy = new NarrativeOutcomeId[source.Count];
            for (var index = 0; index < source.Count; index++)
            {
                var outcome = source[index];
                if (string.IsNullOrWhiteSpace(outcome.Value))
                {
                    throw new ArgumentException("Narrative outcome ID cannot be empty.", nameof(source));
                }

                for (var existingIndex = 0; existingIndex < index; existingIndex++)
                {
                    if (copy[existingIndex].Equals(outcome))
                    {
                        throw new ArgumentException("Narrative outcomes must be unique.", nameof(source));
                    }
                }

                copy[index] = outcome;
            }

            return copy;
        }
    }
}

using System;
using System.Collections.Generic;

namespace LangHong.Narrative.Domain
{
    public sealed class DialogueNode
    {
        public const int MaximumChoiceCount = 3;
        private readonly DialogueChoice[] choices;

        public DialogueNode(
            DialogueNodeId id,
            NarrativeSpeakerId speakerId,
            NarrativeLocalizationKey lineKey,
            IReadOnlyList<DialogueChoice> choices)
        {
            if (string.IsNullOrWhiteSpace(id.Value))
            {
                throw new ArgumentException("Dialogue node ID cannot be empty.", nameof(id));
            }

            if (string.IsNullOrWhiteSpace(speakerId.Value))
            {
                throw new ArgumentException("Dialogue speaker ID cannot be empty.", nameof(speakerId));
            }

            if (string.IsNullOrWhiteSpace(lineKey.Value))
            {
                throw new ArgumentException("Dialogue line key cannot be empty.", nameof(lineKey));
            }

            if (choices == null)
            {
                throw new ArgumentNullException(nameof(choices));
            }

            if (choices.Count == 0 || choices.Count > MaximumChoiceCount)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(choices),
                    $"A dialogue node needs between 1 and {MaximumChoiceCount} choices.");
            }

            this.choices = new DialogueChoice[choices.Count];
            for (var index = 0; index < choices.Count; index++)
            {
                var choice = choices[index] ??
                             throw new ArgumentException("Dialogue choice cannot be null.", nameof(choices));
                for (var existingIndex = 0; existingIndex < index; existingIndex++)
                {
                    if (this.choices[existingIndex].Id.Equals(choice.Id))
                    {
                        throw new ArgumentException("Choice IDs must be unique within a node.", nameof(choices));
                    }
                }

                this.choices[index] = choice;
            }

            Id = id;
            SpeakerId = speakerId;
            LineKey = lineKey;
        }

        public DialogueNodeId Id { get; }
        public NarrativeSpeakerId SpeakerId { get; }
        public NarrativeLocalizationKey LineKey { get; }
        public int ChoiceCount => choices.Length;

        public DialogueChoice GetChoice(int index)
        {
            return choices[index];
        }

        public bool TryGetChoice(DialogueChoiceId id, out DialogueChoice choice)
        {
            for (var index = 0; index < choices.Length; index++)
            {
                if (choices[index].Id.Equals(id))
                {
                    choice = choices[index];
                    return true;
                }
            }

            choice = null;
            return false;
        }
    }
}

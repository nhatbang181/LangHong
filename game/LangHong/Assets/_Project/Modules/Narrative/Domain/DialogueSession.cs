using System;

namespace LangHong.Narrative.Domain
{
    public enum DialogueSessionStatus
    {
        Active = 0,
        Completed = 1
    }

    public sealed class DialogueSessionState
    {
        public DialogueSessionState(
            DialogueGraphId graphId,
            int graphVersion,
            DialogueNodeId currentNodeId,
            long revision,
            DialogueSessionStatus status)
        {
            if (string.IsNullOrWhiteSpace(graphId.Value))
            {
                throw new ArgumentException("Dialogue graph ID cannot be empty.", nameof(graphId));
            }

            if (graphVersion <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(graphVersion));
            }

            if (string.IsNullOrWhiteSpace(currentNodeId.Value))
            {
                throw new ArgumentException("Current dialogue node ID cannot be empty.", nameof(currentNodeId));
            }

            if (revision < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(revision));
            }

            if (status != DialogueSessionStatus.Active && status != DialogueSessionStatus.Completed)
            {
                throw new ArgumentOutOfRangeException(nameof(status));
            }

            GraphId = graphId;
            GraphVersion = graphVersion;
            CurrentNodeId = currentNodeId;
            Revision = revision;
            Status = status;
        }

        public DialogueGraphId GraphId { get; }
        public int GraphVersion { get; }
        public DialogueNodeId CurrentNodeId { get; }
        public long Revision { get; }
        public DialogueSessionStatus Status { get; }
    }

    public sealed class DialogueTransition
    {
        private readonly NarrativeOutcomeId[] outcomes;

        public DialogueTransition(DialogueSessionState state, NarrativeOutcomeId[] outcomes)
        {
            State = state ?? throw new ArgumentNullException(nameof(state));
            if (outcomes == null)
            {
                throw new ArgumentNullException(nameof(outcomes));
            }

            this.outcomes = new NarrativeOutcomeId[outcomes.Length];
            Array.Copy(outcomes, this.outcomes, outcomes.Length);
        }

        public DialogueSessionState State { get; }
        public int OutcomeCount => outcomes.Length;

        public NarrativeOutcomeId GetOutcome(int index)
        {
            return outcomes[index];
        }
    }
}

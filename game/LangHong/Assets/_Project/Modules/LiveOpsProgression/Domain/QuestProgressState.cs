using System;

namespace LangHong.LiveOpsProgression.Domain
{
    public enum QuestProgressStatus
    {
        Active = 0,
        Completed = 1,
        Claimed = 2,
        Expired = 3,
        Cancelled = 4
    }

    public sealed class QuestProgressState
    {
        private readonly long[] objectiveAmounts;

        internal QuestProgressState(
            QuestDefinitionId definitionId,
            int definitionVersion,
            int version,
            QuestProgressStatus status,
            long[] objectiveAmounts)
        {
            DefinitionId = definitionId;
            DefinitionVersion = definitionVersion;
            Version = version;
            Status = status;
            this.objectiveAmounts = (long[])objectiveAmounts.Clone();
        }

        public QuestDefinitionId DefinitionId { get; }
        public int DefinitionVersion { get; }
        public int Version { get; }
        public QuestProgressStatus Status { get; }
        public int ObjectiveCount => objectiveAmounts.Length;

        public long GetObjectiveAmount(int index)
        {
            return objectiveAmounts[index];
        }

        public static QuestProgressState Activate(QuestDefinition definition)
        {
            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            return new QuestProgressState(
                definition.Id,
                definition.Version,
                0,
                QuestProgressStatus.Active,
                new long[definition.ObjectiveCount]);
        }

        internal long[] CopyObjectiveAmounts()
        {
            return (long[])objectiveAmounts.Clone();
        }

    }
}

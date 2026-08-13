using System;
using System.Collections.Generic;

namespace LangHong.LiveOpsProgression.Domain
{
    public sealed class QuestDefinition
    {
        private readonly QuestObjectiveDefinition[] objectives;

        public QuestDefinition(
            QuestDefinitionId id,
            int version,
            IReadOnlyList<QuestObjectiveDefinition> objectives)
        {
            if (string.IsNullOrWhiteSpace(id.Value))
            {
                throw new ArgumentException("Quest definition ID cannot be empty.", nameof(id));
            }

            if (version <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(version));
            }

            if (objectives == null)
            {
                throw new ArgumentNullException(nameof(objectives));
            }

            if (objectives.Count == 0)
            {
                throw new ArgumentException("A quest needs at least one objective.", nameof(objectives));
            }

            this.objectives = new QuestObjectiveDefinition[objectives.Count];
            for (var index = 0; index < objectives.Count; index++)
            {
                var objective = objectives[index] ??
                                throw new ArgumentException("Quest objective cannot be null.", nameof(objectives));
                for (var existingIndex = 0; existingIndex < index; existingIndex++)
                {
                    if (this.objectives[existingIndex].Id.Equals(objective.Id))
                    {
                        throw new ArgumentException("Quest objective IDs must be unique.", nameof(objectives));
                    }
                }

                this.objectives[index] = objective;
            }

            Id = id;
            Version = version;
        }

        public QuestDefinitionId Id { get; }
        public int Version { get; }
        public int ObjectiveCount => objectives.Length;

        public QuestObjectiveDefinition GetObjective(int index)
        {
            return objectives[index];
        }
    }
}

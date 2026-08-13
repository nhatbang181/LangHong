using System;

namespace LangHong.LiveOpsProgression.Domain
{
    public sealed class QuestObjectiveDefinition
    {
        public QuestObjectiveDefinition(
            QuestObjectiveId id,
            ProgressMetricId metricId,
            long targetAmount,
            bool hasSubjectFilter = false,
            ProgressSubjectId subjectFilter = default)
        {
            if (string.IsNullOrWhiteSpace(id.Value))
            {
                throw new ArgumentException("Quest objective ID cannot be empty.", nameof(id));
            }

            if (string.IsNullOrWhiteSpace(metricId.Value))
            {
                throw new ArgumentException("Progress metric ID cannot be empty.", nameof(metricId));
            }

            if (targetAmount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(targetAmount));
            }

            if (hasSubjectFilter && string.IsNullOrWhiteSpace(subjectFilter.Value))
            {
                throw new ArgumentException(
                    "A filtered objective requires a valid subject ID.",
                    nameof(subjectFilter));
            }

            Id = id;
            MetricId = metricId;
            TargetAmount = targetAmount;
            HasSubjectFilter = hasSubjectFilter;
            SubjectFilter = subjectFilter;
        }

        public QuestObjectiveId Id { get; }
        public ProgressMetricId MetricId { get; }
        public long TargetAmount { get; }
        public bool HasSubjectFilter { get; }
        public ProgressSubjectId SubjectFilter { get; }

        public bool Matches(ObjectiveProgressSignal signal)
        {
            if (!MetricId.Equals(signal.MetricId))
            {
                return false;
            }

            return !HasSubjectFilter ||
                   (signal.HasSubject && SubjectFilter.Equals(signal.SubjectId));
        }
    }
}

using System;

namespace LangHong.LiveOpsProgression.Domain
{
    public readonly struct ObjectiveProgressSignal
    {
        public ObjectiveProgressSignal(
            ProgressSignalId id,
            ProgressMetricId metricId,
            long amount,
            bool hasSubject = false,
            ProgressSubjectId subjectId = default)
        {
            if (string.IsNullOrWhiteSpace(id.Value))
            {
                throw new ArgumentException("Progress signal ID cannot be empty.", nameof(id));
            }

            if (string.IsNullOrWhiteSpace(metricId.Value))
            {
                throw new ArgumentException("Progress metric ID cannot be empty.", nameof(metricId));
            }

            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            if (hasSubject && string.IsNullOrWhiteSpace(subjectId.Value))
            {
                throw new ArgumentException(
                    "A subject-bearing signal requires a valid subject ID.",
                    nameof(subjectId));
            }

            Id = id;
            MetricId = metricId;
            Amount = amount;
            HasSubject = hasSubject;
            SubjectId = subjectId;
        }

        public ProgressSignalId Id { get; }
        public ProgressMetricId MetricId { get; }
        public long Amount { get; }
        public bool HasSubject { get; }
        public ProgressSubjectId SubjectId { get; }
    }
}

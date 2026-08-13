using System;

namespace LangHong.LiveOpsProgression.Domain
{
    public readonly struct QuestDefinitionId : IEquatable<QuestDefinitionId>
    {
        public QuestDefinitionId(string value) { Value = Validate(value, nameof(value)); }
        public string Value { get; }
        public bool Equals(QuestDefinitionId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is QuestDefinitionId other && Equals(other);
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value ?? string.Empty);
        private static string Validate(string value, string parameterName) =>
            string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Quest definition ID cannot be empty.", parameterName)
                : value;
    }

    public readonly struct QuestObjectiveId : IEquatable<QuestObjectiveId>
    {
        public QuestObjectiveId(string value) { Value = Validate(value, nameof(value)); }
        public string Value { get; }
        public bool Equals(QuestObjectiveId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is QuestObjectiveId other && Equals(other);
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value ?? string.Empty);
        private static string Validate(string value, string parameterName) =>
            string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Quest objective ID cannot be empty.", parameterName)
                : value;
    }

    public readonly struct ProgressMetricId : IEquatable<ProgressMetricId>
    {
        public ProgressMetricId(string value) { Value = Validate(value, nameof(value)); }
        public string Value { get; }
        public bool Equals(ProgressMetricId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is ProgressMetricId other && Equals(other);
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value ?? string.Empty);
        private static string Validate(string value, string parameterName) =>
            string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Progress metric ID cannot be empty.", parameterName)
                : value;
    }

    public readonly struct ProgressSubjectId : IEquatable<ProgressSubjectId>
    {
        public ProgressSubjectId(string value) { Value = Validate(value, nameof(value)); }
        public string Value { get; }
        public bool Equals(ProgressSubjectId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is ProgressSubjectId other && Equals(other);
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value ?? string.Empty);
        private static string Validate(string value, string parameterName) =>
            string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Progress subject ID cannot be empty.", parameterName)
                : value;
    }

    public readonly struct ProgressSignalId : IEquatable<ProgressSignalId>
    {
        public ProgressSignalId(string value) { Value = Validate(value, nameof(value)); }
        public string Value { get; }
        public bool Equals(ProgressSignalId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is ProgressSignalId other && Equals(other);
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value ?? string.Empty);
        private static string Validate(string value, string parameterName) =>
            string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Progress signal ID cannot be empty.", parameterName)
                : value;
    }
}

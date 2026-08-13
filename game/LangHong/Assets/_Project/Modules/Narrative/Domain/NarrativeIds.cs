using System;

namespace LangHong.Narrative.Domain
{
    public readonly struct DialogueGraphId : IEquatable<DialogueGraphId>
    {
        public DialogueGraphId(string value) { Value = NarrativeIdGuard.Required(value, nameof(value)); }
        public string Value { get; }
        public bool Equals(DialogueGraphId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is DialogueGraphId other && Equals(other);
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value ?? string.Empty);
    }

    public readonly struct DialogueNodeId : IEquatable<DialogueNodeId>
    {
        public DialogueNodeId(string value) { Value = NarrativeIdGuard.Required(value, nameof(value)); }
        public string Value { get; }
        public bool Equals(DialogueNodeId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is DialogueNodeId other && Equals(other);
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value ?? string.Empty);
    }

    public readonly struct DialogueChoiceId : IEquatable<DialogueChoiceId>
    {
        public DialogueChoiceId(string value) { Value = NarrativeIdGuard.Required(value, nameof(value)); }
        public string Value { get; }
        public bool Equals(DialogueChoiceId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is DialogueChoiceId other && Equals(other);
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value ?? string.Empty);
    }

    public readonly struct NarrativeSpeakerId : IEquatable<NarrativeSpeakerId>
    {
        public NarrativeSpeakerId(string value) { Value = NarrativeIdGuard.Required(value, nameof(value)); }
        public string Value { get; }
        public bool Equals(NarrativeSpeakerId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is NarrativeSpeakerId other && Equals(other);
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value ?? string.Empty);
    }

    public readonly struct NarrativeLocalizationKey : IEquatable<NarrativeLocalizationKey>
    {
        public NarrativeLocalizationKey(string value) { Value = NarrativeIdGuard.Required(value, nameof(value)); }
        public string Value { get; }
        public bool Equals(NarrativeLocalizationKey other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is NarrativeLocalizationKey other && Equals(other);
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value ?? string.Empty);
    }

    public readonly struct NarrativeFactId : IEquatable<NarrativeFactId>
    {
        public NarrativeFactId(string value) { Value = NarrativeIdGuard.Required(value, nameof(value)); }
        public string Value { get; }
        public bool Equals(NarrativeFactId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is NarrativeFactId other && Equals(other);
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value ?? string.Empty);
    }

    public readonly struct NarrativeOutcomeId : IEquatable<NarrativeOutcomeId>
    {
        public NarrativeOutcomeId(string value) { Value = NarrativeIdGuard.Required(value, nameof(value)); }
        public string Value { get; }
        public bool Equals(NarrativeOutcomeId other) => string.Equals(Value, other.Value, StringComparison.Ordinal);
        public override bool Equals(object obj) => obj is NarrativeOutcomeId other && Equals(other);
        public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(Value ?? string.Empty);
    }

    internal static class NarrativeIdGuard
    {
        public static string Required(string value, string parameterName)
        {
            return string.IsNullOrWhiteSpace(value)
                ? throw new ArgumentException("Narrative ID cannot be empty.", parameterName)
                : value;
        }
    }
}

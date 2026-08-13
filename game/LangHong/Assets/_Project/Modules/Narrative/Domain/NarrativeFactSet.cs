using System;
using System.Collections.Generic;

namespace LangHong.Narrative.Domain
{
    public sealed class NarrativeFactSet
    {
        private readonly NarrativeFactId[] facts;

        public NarrativeFactSet(IReadOnlyList<NarrativeFactId> facts)
        {
            if (facts == null)
            {
                throw new ArgumentNullException(nameof(facts));
            }

            this.facts = new NarrativeFactId[facts.Count];
            for (var index = 0; index < facts.Count; index++)
            {
                var fact = facts[index];
                if (string.IsNullOrWhiteSpace(fact.Value))
                {
                    throw new ArgumentException("Narrative fact ID cannot be empty.", nameof(facts));
                }

                for (var existingIndex = 0; existingIndex < index; existingIndex++)
                {
                    if (this.facts[existingIndex].Equals(fact))
                    {
                        throw new ArgumentException("Narrative facts must be unique.", nameof(facts));
                    }
                }

                this.facts[index] = fact;
            }
        }

        public static NarrativeFactSet Empty { get; } = new NarrativeFactSet(Array.Empty<NarrativeFactId>());

        public int Count => facts.Length;

        public bool Contains(NarrativeFactId fact)
        {
            for (var index = 0; index < facts.Length; index++)
            {
                if (facts[index].Equals(fact))
                {
                    return true;
                }
            }

            return false;
        }
    }
}

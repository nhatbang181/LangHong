using System;
using System.Collections.Generic;

namespace LangHong.Farming.Domain
{
    public sealed class CropGrowthDefinition
    {
        private const int MinimumVisualStageCount = 2;
        private readonly long[] stageStartOffsetsSeconds;

        public CropGrowthDefinition(
            CropDefinitionId id,
            int version,
            IReadOnlyList<long> stageStartOffsetsSeconds,
            int baseHarvestQuantity,
            int expectedCareCredits)
        {
            if (string.IsNullOrWhiteSpace(id.Value))
            {
                throw new ArgumentException("Crop definition ID cannot be empty.", nameof(id));
            }

            if (version <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(version));
            }

            if (stageStartOffsetsSeconds == null)
            {
                throw new ArgumentNullException(nameof(stageStartOffsetsSeconds));
            }

            if (stageStartOffsetsSeconds.Count < MinimumVisualStageCount)
            {
                throw new ArgumentException(
                    "A crop needs at least a planted and a ready visual stage.",
                    nameof(stageStartOffsetsSeconds));
            }

            if (stageStartOffsetsSeconds[0] != 0)
            {
                throw new ArgumentException(
                    "The first crop stage must start at zero elapsed seconds.",
                    nameof(stageStartOffsetsSeconds));
            }

            this.stageStartOffsetsSeconds = new long[stageStartOffsetsSeconds.Count];
            for (var index = 0; index < stageStartOffsetsSeconds.Count; index++)
            {
                var offset = stageStartOffsetsSeconds[index];
                if (offset < 0 || (index > 0 && offset <= stageStartOffsetsSeconds[index - 1]))
                {
                    throw new ArgumentException(
                        "Crop stage offsets must be non-negative and strictly increasing.",
                        nameof(stageStartOffsetsSeconds));
                }

                this.stageStartOffsetsSeconds[index] = offset;
            }

            if (baseHarvestQuantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(baseHarvestQuantity));
            }

            if (expectedCareCredits < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(expectedCareCredits));
            }

            Id = id;
            Version = version;
            BaseHarvestQuantity = baseHarvestQuantity;
            ExpectedCareCredits = expectedCareCredits;
        }

        public CropDefinitionId Id { get; }

        public int Version { get; }

        public int BaseHarvestQuantity { get; }

        public int ExpectedCareCredits { get; }

        public int StageCount => stageStartOffsetsSeconds.Length;

        public long MaturitySeconds => stageStartOffsetsSeconds[stageStartOffsetsSeconds.Length - 1];

        public int ResolveStageIndex(long elapsedSeconds)
        {
            if (elapsedSeconds < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(elapsedSeconds));
            }

            for (var index = stageStartOffsetsSeconds.Length - 1; index >= 0; index--)
            {
                if (elapsedSeconds >= stageStartOffsetsSeconds[index])
                {
                    return index;
                }
            }

            return 0;
        }
    }
}

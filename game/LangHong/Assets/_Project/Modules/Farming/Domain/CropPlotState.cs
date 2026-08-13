using System;

namespace LangHong.Farming.Domain
{
    public sealed class CropPlotState
    {
        internal const long NoCareWindow = -1;

        private CropPlotState(
            FarmPlotId plotId,
            int version,
            bool hasCrop,
            CropDefinitionId cropDefinitionId,
            int cropDefinitionVersion,
            long plantedAtUnixSeconds,
            long lastCareWindowIndex,
            int careCredits)
        {
            if (version < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(version));
            }

            PlotId = plotId;
            Version = version;
            HasCrop = hasCrop;
            CropDefinitionId = cropDefinitionId;
            CropDefinitionVersion = cropDefinitionVersion;
            PlantedAtUnixSeconds = plantedAtUnixSeconds;
            LastCareWindowIndex = lastCareWindowIndex;
            CareCredits = careCredits;
        }

        public FarmPlotId PlotId { get; }

        public int Version { get; }

        public bool HasCrop { get; }

        public CropDefinitionId CropDefinitionId { get; }

        public int CropDefinitionVersion { get; }

        public long PlantedAtUnixSeconds { get; }

        public long LastCareWindowIndex { get; }

        public int CareCredits { get; }

        public static CropPlotState Empty(FarmPlotId plotId, int version = 0)
        {
            if (string.IsNullOrWhiteSpace(plotId.Value))
            {
                throw new ArgumentException("Farm plot ID cannot be empty.", nameof(plotId));
            }

            return new CropPlotState(
                plotId,
                version,
                false,
                default,
                0,
                0,
                NoCareWindow,
                0);
        }

        internal static CropPlotState Planted(
            CropPlotState current,
            CropGrowthDefinition definition,
            long plantedAtUnixSeconds)
        {
            return new CropPlotState(
                current.PlotId,
                checked(current.Version + 1),
                true,
                definition.Id,
                definition.Version,
                plantedAtUnixSeconds,
                NoCareWindow,
                0);
        }

        internal CropPlotState AddCare(long careWindowIndex, int maximumCareCredits)
        {
            var nextCredits = Math.Min(maximumCareCredits, checked(CareCredits + 1));
            return new CropPlotState(
                PlotId,
                checked(Version + 1),
                true,
                CropDefinitionId,
                CropDefinitionVersion,
                PlantedAtUnixSeconds,
                careWindowIndex,
                nextCredits);
        }

        internal CropPlotState Clear()
        {
            return Empty(PlotId, checked(Version + 1));
        }
    }

    public readonly struct CropPlotView
    {
        public CropPlotView(
            int stageIndex,
            int stageCount,
            bool isReady,
            long elapsedSeconds,
            int careCredits)
        {
            StageIndex = stageIndex;
            StageCount = stageCount;
            IsReady = isReady;
            ElapsedSeconds = elapsedSeconds;
            CareCredits = careCredits;
        }

        public int StageIndex { get; }

        public int StageCount { get; }

        public bool IsReady { get; }

        public long ElapsedSeconds { get; }

        public int CareCredits { get; }
    }
}

using System;
using LangHong.Foundation.DomainPrimitives;

namespace LangHong.Farming.Domain
{
    public sealed class CropGrowthEngine
    {
        private readonly CropCareRules careRules;
        private readonly CropQualityRules qualityRules;

        public CropGrowthEngine(CropCareRules careRules, CropQualityRules qualityRules)
        {
            this.careRules = careRules ?? throw new ArgumentNullException(nameof(careRules));
            this.qualityRules = qualityRules ?? throw new ArgumentNullException(nameof(qualityRules));
        }

        public Result<CropPlotState> Plant(
            CropPlotState current,
            CropGrowthDefinition definition,
            long trustedNowUnixSeconds)
        {
            if (current == null)
            {
                throw new ArgumentNullException(nameof(current));
            }

            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            if (trustedNowUnixSeconds < 0)
            {
                return Result<CropPlotState>.Failure("farming.clock.invalid");
            }

            if (current.HasCrop)
            {
                return Result<CropPlotState>.Failure("farming.plot.occupied");
            }

            return Result<CropPlotState>.Success(
                CropPlotState.Planted(current, definition, trustedNowUnixSeconds));
        }

        public Result<CropPlotView> Inspect(
            CropPlotState current,
            CropGrowthDefinition definition,
            long trustedNowUnixSeconds)
        {
            var validation = ValidateGrowingPlot(current, definition, trustedNowUnixSeconds);
            if (validation.IsFailure)
            {
                return Result<CropPlotView>.Failure(validation.ErrorCode);
            }

            var elapsedSeconds = validation.Value;
            return Result<CropPlotView>.Success(new CropPlotView(
                definition.ResolveStageIndex(elapsedSeconds),
                definition.StageCount,
                elapsedSeconds >= definition.MaturitySeconds,
                elapsedSeconds,
                current.CareCredits));
        }

        public Result<CropPlotState> Water(
            CropPlotState current,
            CropGrowthDefinition definition,
            long trustedNowUnixSeconds)
        {
            var view = Inspect(current, definition, trustedNowUnixSeconds);
            if (view.IsFailure)
            {
                return Result<CropPlotState>.Failure(view.ErrorCode);
            }

            if (view.Value.IsReady)
            {
                return Result<CropPlotState>.Failure("farming.crop.already_ready");
            }

            var careWindowIndex = view.Value.ElapsedSeconds / careRules.CareWindowSeconds;
            if (careWindowIndex == current.LastCareWindowIndex ||
                current.CareCredits >= definition.ExpectedCareCredits)
            {
                return Result<CropPlotState>.Success(current);
            }

            return Result<CropPlotState>.Success(
                current.AddCare(careWindowIndex, definition.ExpectedCareCredits));
        }

        public Result<CropHarvestTransition> Harvest(
            CropPlotState current,
            CropGrowthDefinition definition,
            long trustedNowUnixSeconds)
        {
            var view = Inspect(current, definition, trustedNowUnixSeconds);
            if (view.IsFailure)
            {
                return Result<CropHarvestTransition>.Failure(view.ErrorCode);
            }

            if (!view.Value.IsReady)
            {
                return Result<CropHarvestTransition>.Failure("farming.crop.not_ready");
            }

            var quality = qualityRules.Resolve(
                current.CareCredits,
                definition.ExpectedCareCredits);
            return Result<CropHarvestTransition>.Success(new CropHarvestTransition(
                current.Clear(),
                definition.Id,
                definition.BaseHarvestQuantity,
                quality));
        }

        private static Result<long> ValidateGrowingPlot(
            CropPlotState current,
            CropGrowthDefinition definition,
            long trustedNowUnixSeconds)
        {
            if (current == null)
            {
                throw new ArgumentNullException(nameof(current));
            }

            if (definition == null)
            {
                throw new ArgumentNullException(nameof(definition));
            }

            if (!current.HasCrop)
            {
                return Result<long>.Failure("farming.plot.empty");
            }

            if (!current.CropDefinitionId.Equals(definition.Id) ||
                current.CropDefinitionVersion != definition.Version)
            {
                return Result<long>.Failure("farming.crop.definition_mismatch");
            }

            if (trustedNowUnixSeconds < current.PlantedAtUnixSeconds)
            {
                return Result<long>.Failure("farming.clock.regressed");
            }

            return Result<long>.Success(trustedNowUnixSeconds - current.PlantedAtUnixSeconds);
        }
    }
}

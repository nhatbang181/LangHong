using LangHong.Farming.Domain;
using NUnit.Framework;

namespace LangHong.Farming.Tests
{
    public sealed class CropGrowthEngineTests
    {
        private static readonly CropGrowthDefinition Definition = new CropGrowthDefinition(
            new CropDefinitionId("crop.test.greens"),
            1,
            new long[] { 0, 10, 20 },
            2,
            2);

        private static readonly CropGrowthEngine Engine = new CropGrowthEngine(
            new CropCareRules(10),
            new CropQualityRules(500, 1000));

        [Test]
        public void PlantAndInspectResolveConfiguredStages()
        {
            var planted = PlantAt(100);

            var middle = Engine.Inspect(planted, Definition, 115);
            var ready = Engine.Inspect(planted, Definition, 120);

            Assert.That(middle.IsSuccess, Is.True);
            Assert.That(middle.Value.StageIndex, Is.EqualTo(1));
            Assert.That(middle.Value.IsReady, Is.False);
            Assert.That(ready.Value.StageIndex, Is.EqualTo(2));
            Assert.That(ready.Value.IsReady, Is.True);
        }

        [Test]
        public void WaterIsIdempotentWithinOneCareWindow()
        {
            var planted = PlantAt(100);

            var first = Engine.Water(planted, Definition, 101);
            var duplicate = Engine.Water(first.Value, Definition, 109);
            var nextWindow = Engine.Water(duplicate.Value, Definition, 110);

            Assert.That(first.Value.CareCredits, Is.EqualTo(1));
            Assert.That(duplicate.Value.Version, Is.EqualTo(first.Value.Version));
            Assert.That(nextWindow.Value.CareCredits, Is.EqualTo(2));
        }

        [Test]
        public void MatureCropHarvestReturnsOutcomeAndClearsPlot()
        {
            var planted = PlantAt(100);
            var caredOnce = Engine.Water(planted, Definition, 101).Value;

            var harvested = Engine.Harvest(caredOnce, Definition, 120);

            Assert.That(harvested.IsSuccess, Is.True);
            Assert.That(harvested.Value.Quantity, Is.EqualTo(2));
            Assert.That(harvested.Value.QualityTier, Is.EqualTo(CropQualityTier.Good));
            Assert.That(harvested.Value.NextState.HasCrop, Is.False);
        }

        [Test]
        public void ClockRegressionDoesNotMutateCrop()
        {
            var planted = PlantAt(100);

            var result = Engine.Inspect(planted, Definition, 99);

            Assert.That(result.IsFailure, Is.True);
            Assert.That(result.ErrorCode, Is.EqualTo("farming.clock.regressed"));
            Assert.That(planted.HasCrop, Is.True);
        }

        private static CropPlotState PlantAt(long unixSeconds)
        {
            var empty = CropPlotState.Empty(new FarmPlotId("plot.test.01"));
            var planted = Engine.Plant(empty, Definition, unixSeconds);
            Assert.That(planted.IsSuccess, Is.True);
            return planted.Value;
        }
    }
}

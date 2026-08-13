using System;

namespace LangHong.Farming.Domain
{
    public enum CropQualityTier
    {
        Standard = 0,
        Good = 1,
        Excellent = 2
    }

    public sealed class CropQualityRules
    {
        private const int CompleteRatioPermille = 1000;

        public CropQualityRules(int goodThresholdPermille, int excellentThresholdPermille)
        {
            if (goodThresholdPermille < 0 || goodThresholdPermille > CompleteRatioPermille)
            {
                throw new ArgumentOutOfRangeException(nameof(goodThresholdPermille));
            }

            if (excellentThresholdPermille < goodThresholdPermille ||
                excellentThresholdPermille > CompleteRatioPermille)
            {
                throw new ArgumentOutOfRangeException(nameof(excellentThresholdPermille));
            }

            GoodThresholdPermille = goodThresholdPermille;
            ExcellentThresholdPermille = excellentThresholdPermille;
        }

        public int GoodThresholdPermille { get; }

        public int ExcellentThresholdPermille { get; }

        public CropQualityTier Resolve(int careCredits, int expectedCareCredits)
        {
            if (careCredits < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(careCredits));
            }

            if (expectedCareCredits <= 0)
            {
                return CropQualityTier.Standard;
            }

            var ratioPermille = (int)Math.Min(
                CompleteRatioPermille,
                ((long)careCredits * CompleteRatioPermille) / expectedCareCredits);
            if (ratioPermille >= ExcellentThresholdPermille)
            {
                return CropQualityTier.Excellent;
            }

            return ratioPermille >= GoodThresholdPermille
                ? CropQualityTier.Good
                : CropQualityTier.Standard;
        }
    }
}

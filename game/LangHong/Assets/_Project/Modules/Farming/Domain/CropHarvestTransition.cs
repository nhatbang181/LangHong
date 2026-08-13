namespace LangHong.Farming.Domain
{
    public readonly struct CropHarvestTransition
    {
        public CropHarvestTransition(
            CropPlotState nextState,
            CropDefinitionId cropDefinitionId,
            int quantity,
            CropQualityTier qualityTier)
        {
            NextState = nextState;
            CropDefinitionId = cropDefinitionId;
            Quantity = quantity;
            QualityTier = qualityTier;
        }

        public CropPlotState NextState { get; }

        public CropDefinitionId CropDefinitionId { get; }

        public int Quantity { get; }

        public CropQualityTier QualityTier { get; }
    }
}

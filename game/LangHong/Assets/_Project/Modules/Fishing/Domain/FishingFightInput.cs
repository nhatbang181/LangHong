namespace LangHong.Fishing.Domain
{
    public readonly struct FishingFightInput
    {
        public FishingFightInput(bool isReeling)
        {
            IsReeling = isReeling;
        }

        public bool IsReeling { get; }
    }

    public readonly struct FishPressureFrame
    {
        public FishPressureFrame(int distancePullQ, int tensionPressureQ)
        {
            if (distancePullQ < 0)
            {
                throw new System.ArgumentOutOfRangeException(nameof(distancePullQ));
            }

            if (tensionPressureQ < 0)
            {
                throw new System.ArgumentOutOfRangeException(nameof(tensionPressureQ));
            }

            DistancePullQ = distancePullQ;
            TensionPressureQ = tensionPressureQ;
        }

        public int DistancePullQ { get; }

        public int TensionPressureQ { get; }
    }
}

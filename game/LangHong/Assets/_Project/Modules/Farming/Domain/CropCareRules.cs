using System;

namespace LangHong.Farming.Domain
{
    public sealed class CropCareRules
    {
        public CropCareRules(long careWindowSeconds)
        {
            if (careWindowSeconds <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(careWindowSeconds));
            }

            CareWindowSeconds = careWindowSeconds;
        }

        public long CareWindowSeconds { get; }
    }
}

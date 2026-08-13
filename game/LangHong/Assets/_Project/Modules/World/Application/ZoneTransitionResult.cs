using LangHong.World.Contracts;

namespace LangHong.World.Application
{
    public readonly struct ZoneTransitionResult
    {
        private ZoneTransitionResult(
            bool isSuccess,
            ZoneId? currentZoneId,
            ZoneSpawnPointV1? spawnPoint,
            string errorCode)
        {
            IsSuccess = isSuccess;
            CurrentZoneId = currentZoneId;
            SpawnPoint = spawnPoint;
            ErrorCode = errorCode;
        }

        public bool IsSuccess { get; }

        public ZoneId? CurrentZoneId { get; }

        public ZoneSpawnPointV1? SpawnPoint { get; }

        public string ErrorCode { get; }

        public static ZoneTransitionResult Success(
            ZoneId currentZoneId,
            ZoneSpawnPointV1 spawnPoint)
        {
            return new ZoneTransitionResult(true, currentZoneId, spawnPoint, string.Empty);
        }

        public static ZoneTransitionResult Failure(ZoneId? currentZoneId, string errorCode)
        {
            return new ZoneTransitionResult(false, currentZoneId, null, errorCode);
        }
    }
}

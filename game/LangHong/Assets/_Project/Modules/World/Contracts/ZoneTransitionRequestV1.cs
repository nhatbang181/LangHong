using System;

namespace LangHong.World.Contracts
{
    public readonly struct ZoneTransitionRequestV1
    {
        public ZoneTransitionRequestV1(
            string transitionId,
            ZoneId destinationZoneId,
            SpawnPointId spawnPointId)
        {
            if (string.IsNullOrWhiteSpace(transitionId))
            {
                throw new ArgumentException("Transition ID cannot be empty.", nameof(transitionId));
            }

            TransitionId = transitionId;
            DestinationZoneId = destinationZoneId;
            SpawnPointId = spawnPointId;
        }

        public string TransitionId { get; }

        public ZoneId DestinationZoneId { get; }

        public SpawnPointId SpawnPointId { get; }
    }
}

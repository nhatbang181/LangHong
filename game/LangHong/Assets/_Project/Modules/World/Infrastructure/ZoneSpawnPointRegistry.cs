using System;
using LangHong.World.Contracts;
using UnityEngine;

namespace LangHong.World.Infrastructure
{
    public sealed class ZoneSpawnPointRegistry : MonoBehaviour
    {
        [Serializable]
        private sealed class Entry
        {
            [SerializeField] private string spawnPointId;
            [SerializeField] private Transform location;
            [SerializeField] private WorldFacingV1 facing;

            public string SpawnPointId => spawnPointId;

            public Transform Location => location;

            public WorldFacingV1 Facing => facing;
        }

        [SerializeField] private Entry[] entries = Array.Empty<Entry>();

        public int Resolve(
            SpawnPointId spawnPointId,
            int positionQPerWorldUnit,
            ref ZoneSpawnPointV1 resolved)
        {
            var matchCount = 0;
            foreach (var entry in entries)
            {
                if (entry == null ||
                    entry.Location == null ||
                    !string.Equals(entry.SpawnPointId, spawnPointId.Value, StringComparison.Ordinal))
                {
                    continue;
                }

                matchCount++;
                var position = entry.Location.position;
                resolved = new ZoneSpawnPointV1(
                    spawnPointId,
                    ToPositionQ(position.x, positionQPerWorldUnit),
                    ToPositionQ(position.y, positionQPerWorldUnit),
                    entry.Facing);
            }

            return matchCount;
        }

        private static int ToPositionQ(float value, int positionQPerWorldUnit)
        {
            var scaled = Math.Round((double)value * positionQPerWorldUnit);
            if (scaled < int.MinValue || scaled > int.MaxValue)
            {
                throw new OverflowException("Authored spawn position exceeds fixed-point range.");
            }

            return (int)scaled;
        }
    }
}

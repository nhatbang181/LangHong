using System;
using LangHong.World.Contracts;
using UnityEngine;

namespace LangHong.Bootstrap.Client
{
    [CreateAssetMenu(fileName = "ZoneTransitionTarget", menuName = "Làng Hóng/World/Zone Transition Target")]
    public sealed class ZoneTransitionTargetSO : ScriptableObject
    {
        [SerializeField] private string transitionId;
        [SerializeField] private string zoneId;
        [SerializeField] private string spawnPointId;

        public ZoneTransitionRequestV1 CreateRequest()
        {
            if (string.IsNullOrWhiteSpace(transitionId))
            {
                throw new InvalidOperationException("Transition target requires a stable transition ID.");
            }

            return new ZoneTransitionRequestV1(
                transitionId,
                new ZoneId(zoneId),
                new SpawnPointId(spawnPointId));
        }
    }
}

using System;
using LangHong.World.Contracts;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace LangHong.World.Infrastructure
{
    [CreateAssetMenu(fileName = "ZoneCatalog", menuName = "Làng Hóng/World/Zone Catalog")]
    public sealed class ZoneCatalogAsset : ScriptableObject
    {
        public enum LookupStatus : byte
        {
            Missing = 0,
            Found = 1,
            Duplicate = 2
        }

        [Serializable]
        public sealed class Entry
        {
            [SerializeField] private string zoneId;
            [SerializeField] private ZoneKind zoneKind;
            [SerializeField] private AssetReference sceneReference;

            public string ZoneId => zoneId;

            public ZoneKind ZoneKind => zoneKind;

            public AssetReference SceneReference => sceneReference;
        }

        [SerializeField] private Entry[] entries = Array.Empty<Entry>();

        public LookupStatus Resolve(ZoneId zoneId, out AssetReference sceneReference)
        {
            var matches = 0;
            sceneReference = null;
            foreach (var entry in entries)
            {
                if (entry != null &&
                    string.Equals(entry.ZoneId, zoneId.Value, StringComparison.Ordinal) &&
                    entry.SceneReference != null &&
                    entry.SceneReference.RuntimeKeyIsValid())
                {
                    sceneReference = entry.SceneReference;
                    matches++;
                }
            }

            if (matches == 0)
            {
                return LookupStatus.Missing;
            }

            return matches == 1 ? LookupStatus.Found : LookupStatus.Duplicate;
        }
    }
}

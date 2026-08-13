using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LangHong.Foundation.ApplicationAbstractions;
using LangHong.Foundation.DomainPrimitives;
using LangHong.World.Application;
using LangHong.World.Contracts;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace LangHong.World.Infrastructure
{
    public sealed class AddressableZoneContentLoader : IZoneContentLoader, IZoneSpawnPointResolver
    {
        private readonly ZoneCatalogAsset catalog;
        private readonly IIdentifierGenerator identifierGenerator;
        private readonly int positionQPerWorldUnit;
        private readonly Dictionary<string, AsyncOperationHandle<SceneInstance>> loadedScenes =
            new Dictionary<string, AsyncOperationHandle<SceneInstance>>(StringComparer.Ordinal);

        public AddressableZoneContentLoader(
            ZoneCatalogAsset catalog,
            IIdentifierGenerator identifierGenerator,
            int positionQPerWorldUnit)
        {
            this.catalog = catalog != null ? catalog : throw new ArgumentNullException(nameof(catalog));
            this.identifierGenerator = identifierGenerator ??
                                       throw new ArgumentNullException(nameof(identifierGenerator));
            if (positionQPerWorldUnit <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(positionQPerWorldUnit));
            }

            this.positionQPerWorldUnit = positionQPerWorldUnit;
        }

        public async Task<Result<ZoneContentLease>> LoadAsync(
            ZoneId zoneId,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var lookupStatus = catalog.Resolve(zoneId, out var sceneReference);
            if (lookupStatus == ZoneCatalogAsset.LookupStatus.Missing)
            {
                return Result<ZoneContentLease>.Failure("world.zone.catalog_entry_missing");
            }

            if (lookupStatus == ZoneCatalogAsset.LookupStatus.Duplicate)
            {
                return Result<ZoneContentLease>.Failure("world.zone.catalog_entry_duplicate");
            }

            var handle = Addressables.LoadSceneAsync(
                sceneReference,
                LoadSceneMode.Additive,
                activateOnLoad: true);
            try
            {
                await handle.Task;
                if (handle.Status != AsyncOperationStatus.Succeeded)
                {
                    ReleaseFailedHandle(handle);
                    return Result<ZoneContentLease>.Failure("world.zone.load_failed");
                }

                if (cancellationToken.IsCancellationRequested)
                {
                    await Addressables.UnloadSceneAsync(handle, autoReleaseHandle: true).Task;
                    cancellationToken.ThrowIfCancellationRequested();
                }

                var lease = new ZoneContentLease(identifierGenerator.NewId(), zoneId);
                loadedScenes.Add(lease.Token, handle);
                return Result<ZoneContentLease>.Success(lease);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception)
            {
                ReleaseFailedHandle(handle);
                return Result<ZoneContentLease>.Failure("world.zone.load_failed");
            }
        }

        public async Task<Result<bool>> UnloadAsync(
            ZoneContentLease lease,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!loadedScenes.TryGetValue(lease.Token, out var handle))
            {
                return Result<bool>.Failure("world.zone.lease_not_found");
            }

            try
            {
                var unload = Addressables.UnloadSceneAsync(handle, autoReleaseHandle: true);
                await unload.Task;
                cancellationToken.ThrowIfCancellationRequested();
                if (unload.Status != AsyncOperationStatus.Succeeded)
                {
                    return Result<bool>.Failure("world.zone.unload_failed");
                }

                loadedScenes.Remove(lease.Token);
                return Result<bool>.Success(true);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception)
            {
                return Result<bool>.Failure("world.zone.unload_failed");
            }
        }

        public Task<Result<ZoneSpawnPointV1>> ResolveAsync(
            ZoneContentLease lease,
            SpawnPointId spawnPointId,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (!loadedScenes.TryGetValue(lease.Token, out var handle) ||
                !handle.IsValid() ||
                handle.Status != AsyncOperationStatus.Succeeded)
            {
                return Task.FromResult(
                    Result<ZoneSpawnPointV1>.Failure("world.zone.lease_not_found"));
            }

            try
            {
                var roots = handle.Result.Scene.GetRootGameObjects();
                var matchCount = 0;
                var resolved = default(ZoneSpawnPointV1);
                foreach (var root in roots)
                {
                    var registries = root.GetComponentsInChildren<ZoneSpawnPointRegistry>(includeInactive: true);
                    foreach (var registry in registries)
                    {
                        matchCount += registry.Resolve(
                            spawnPointId,
                            positionQPerWorldUnit,
                            ref resolved);
                    }
                }

                if (matchCount == 0)
                {
                    return Task.FromResult(
                        Result<ZoneSpawnPointV1>.Failure("world.zone.spawn_point_missing"));
                }

                return Task.FromResult(
                    matchCount == 1
                        ? Result<ZoneSpawnPointV1>.Success(resolved)
                        : Result<ZoneSpawnPointV1>.Failure("world.zone.spawn_point_duplicate"));
            }
            catch (OverflowException)
            {
                return Task.FromResult(
                    Result<ZoneSpawnPointV1>.Failure("world.zone.spawn_point_invalid"));
            }
        }

        private static void ReleaseFailedHandle(AsyncOperationHandle<SceneInstance> handle)
        {
            if (handle.IsValid())
            {
                Addressables.Release(handle);
            }
        }
    }
}

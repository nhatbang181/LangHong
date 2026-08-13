using System;
using System.Threading;
using System.Threading.Tasks;
using LangHong.Foundation.DomainPrimitives;
using LangHong.World.Contracts;

namespace LangHong.World.Application
{
    public sealed class ZoneTransitionCoordinator : IDisposable
    {
        private readonly IZoneContentLoader loader;
        private readonly IZoneSpawnPointResolver spawnPointResolver;
        private readonly SemaphoreSlim transitionGate = new SemaphoreSlim(1, 1);
        private ZoneContentLease? currentLease;
        private string lastSuccessfulTransitionId;
        private ZoneId lastSuccessfulDestination;
        private SpawnPointId lastSuccessfulSpawnPoint;
        private ZoneTransitionResult lastSuccessfulResult;

        public ZoneTransitionCoordinator(
            IZoneContentLoader loader,
            IZoneSpawnPointResolver spawnPointResolver)
        {
            this.loader = loader ?? throw new ArgumentNullException(nameof(loader));
            this.spawnPointResolver = spawnPointResolver ??
                                      throw new ArgumentNullException(nameof(spawnPointResolver));
        }

        public ZoneId? CurrentZoneId => currentLease?.ZoneId;

        public async Task<ZoneTransitionResult> TransitionAsync(
            ZoneTransitionRequestV1 request,
            CancellationToken cancellationToken)
        {
            await transitionGate.WaitAsync(cancellationToken).ConfigureAwait(false);
            try
            {
                if (string.Equals(
                        lastSuccessfulTransitionId,
                        request.TransitionId,
                        StringComparison.Ordinal))
                {
                    return lastSuccessfulDestination == request.DestinationZoneId &&
                           lastSuccessfulSpawnPoint.Equals(request.SpawnPointId)
                        ? lastSuccessfulResult
                        : ZoneTransitionResult.Failure(
                            currentLease?.ZoneId,
                            "world.zone.idempotency_conflict");
                }

                if (currentLease.HasValue && currentLease.Value.ZoneId == request.DestinationZoneId)
                {
                    var currentSpawn = await spawnPointResolver
                        .ResolveAsync(currentLease.Value, request.SpawnPointId, cancellationToken)
                        .ConfigureAwait(false);
                    if (currentSpawn.IsFailure)
                    {
                        return ZoneTransitionResult.Failure(
                            currentLease.Value.ZoneId,
                            currentSpawn.ErrorCode);
                    }

                    return RememberSuccess(request, currentLease.Value.ZoneId, currentSpawn.Value);
                }

                var nextResult = await loader
                    .LoadAsync(request.DestinationZoneId, cancellationToken)
                    .ConfigureAwait(false);
                if (nextResult.IsFailure)
                {
                    return ZoneTransitionResult.Failure(
                        currentLease?.ZoneId,
                        nextResult.ErrorCode);
                }

                var nextLease = nextResult.Value;
                Result<ZoneSpawnPointV1> spawnResult;
                try
                {
                    spawnResult = await spawnPointResolver
                        .ResolveAsync(nextLease, request.SpawnPointId, cancellationToken)
                        .ConfigureAwait(false);
                }
                catch (OperationCanceledException)
                {
                    await loader.UnloadAsync(nextLease, CancellationToken.None).ConfigureAwait(false);
                    throw;
                }
                if (spawnResult.IsFailure)
                {
                    var cleanup = await loader
                        .UnloadAsync(nextLease, CancellationToken.None)
                        .ConfigureAwait(false);
                    return cleanup.IsSuccess
                        ? ZoneTransitionResult.Failure(currentLease?.ZoneId, spawnResult.ErrorCode)
                        : ZoneTransitionResult.Failure(currentLease?.ZoneId, "world.zone.rollback_failed");
                }

                if (!currentLease.HasValue)
                {
                    currentLease = nextLease;
                    return RememberSuccess(request, nextLease.ZoneId, spawnResult.Value);
                }

                var previousLease = currentLease.Value;
                var unloadPrevious = await loader
                    .UnloadAsync(previousLease, CancellationToken.None)
                    .ConfigureAwait(false);
                if (unloadPrevious.IsSuccess)
                {
                    currentLease = nextLease;
                    return RememberSuccess(request, nextLease.ZoneId, spawnResult.Value);
                }

                var rollback = await loader
                    .UnloadAsync(nextLease, CancellationToken.None)
                    .ConfigureAwait(false);
                return rollback.IsSuccess
                    ? ZoneTransitionResult.Failure(previousLease.ZoneId, unloadPrevious.ErrorCode)
                    : ZoneTransitionResult.Failure(previousLease.ZoneId, "world.zone.rollback_failed");
            }
            finally
            {
                transitionGate.Release();
            }
        }

        public void Dispose()
        {
            transitionGate.Dispose();
        }

        private ZoneTransitionResult RememberSuccess(
            ZoneTransitionRequestV1 request,
            ZoneId zoneId,
            ZoneSpawnPointV1 spawnPoint)
        {
            lastSuccessfulTransitionId = request.TransitionId;
            lastSuccessfulDestination = request.DestinationZoneId;
            lastSuccessfulSpawnPoint = request.SpawnPointId;
            lastSuccessfulResult = ZoneTransitionResult.Success(zoneId, spawnPoint);
            return lastSuccessfulResult;
        }
    }
}

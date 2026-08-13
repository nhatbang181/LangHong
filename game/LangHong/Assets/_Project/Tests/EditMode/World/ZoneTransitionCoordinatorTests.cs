using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using LangHong.Foundation.DomainPrimitives;
using LangHong.World.Application;
using LangHong.World.Contracts;
using NUnit.Framework;

namespace LangHong.World.Tests
{
    public sealed class ZoneTransitionCoordinatorTests
    {
        [Test]
        public async Task LoadsDestinationBeforeUnloadingCurrentZone()
        {
            var loader = new RecordingZoneLoader();
            using var coordinator = new ZoneTransitionCoordinator(loader, loader);

            await coordinator.TransitionAsync(Request("first", "zone.a"), CancellationToken.None);
            await coordinator.TransitionAsync(Request("second", "zone.b"), CancellationToken.None);

            Assert.That(loader.Calls, Is.EqualTo(new[]
            {
                "load:zone.a",
                "resolve:zone.a:spawn.entry",
                "load:zone.b",
                "resolve:zone.b:spawn.entry",
                "unload:zone.a"
            }));
            Assert.That(coordinator.CurrentZoneId, Is.EqualTo(new ZoneId("zone.b")));
        }

        [Test]
        public async Task LoadFailureKeepsCurrentZone()
        {
            var loader = new RecordingZoneLoader();
            using var coordinator = new ZoneTransitionCoordinator(loader, loader);
            await coordinator.TransitionAsync(Request("first", "zone.a"), CancellationToken.None);
            loader.FailNextLoad = true;

            var result = await coordinator.TransitionAsync(
                Request("second", "zone.b"),
                CancellationToken.None);

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(coordinator.CurrentZoneId, Is.EqualTo(new ZoneId("zone.a")));
            Assert.That(loader.Calls, Does.Not.Contain("unload:zone.a"));
        }

        [Test]
        public async Task UnloadFailureRollsBackNewZone()
        {
            var loader = new RecordingZoneLoader();
            using var coordinator = new ZoneTransitionCoordinator(loader, loader);
            await coordinator.TransitionAsync(Request("first", "zone.a"), CancellationToken.None);
            loader.FailNextUnload = true;

            var result = await coordinator.TransitionAsync(
                Request("second", "zone.b"),
                CancellationToken.None);

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(coordinator.CurrentZoneId, Is.EqualTo(new ZoneId("zone.a")));
            Assert.That(loader.Calls, Does.Contain("unload:zone.b"));
        }

        [Test]
        public async Task DuplicateTransitionIdReturnsCachedReceipt()
        {
            var loader = new RecordingZoneLoader();
            using var coordinator = new ZoneTransitionCoordinator(loader, loader);
            var request = Request("same-receipt", "zone.a");

            var first = await coordinator.TransitionAsync(request, CancellationToken.None);
            var second = await coordinator.TransitionAsync(request, CancellationToken.None);

            Assert.That(first.IsSuccess, Is.True);
            Assert.That(second.IsSuccess, Is.True);
            Assert.That(loader.Calls, Is.EqualTo(new[]
            {
                "load:zone.a",
                "resolve:zone.a:spawn.entry"
            }));
        }

        [Test]
        public async Task MissingSpawnRollsBackDestinationAndKeepsCurrentZone()
        {
            var loader = new RecordingZoneLoader();
            using var coordinator = new ZoneTransitionCoordinator(loader, loader);
            await coordinator.TransitionAsync(Request("first", "zone.a"), CancellationToken.None);
            loader.FailNextResolve = true;

            var result = await coordinator.TransitionAsync(
                Request("second", "zone.b"),
                CancellationToken.None);

            Assert.That(result.IsSuccess, Is.False);
            Assert.That(result.ErrorCode, Is.EqualTo("test.spawn_missing"));
            Assert.That(coordinator.CurrentZoneId, Is.EqualTo(new ZoneId("zone.a")));
            Assert.That(loader.Calls, Does.Contain("unload:zone.b"));
            Assert.That(loader.Calls, Does.Not.Contain("unload:zone.a"));
        }

        private static ZoneTransitionRequestV1 Request(string id, string destination)
        {
            return new ZoneTransitionRequestV1(
                id,
                new ZoneId(destination),
                new SpawnPointId("spawn.entry"));
        }

        private sealed class RecordingZoneLoader : IZoneContentLoader, IZoneSpawnPointResolver
        {
            public List<string> Calls { get; } = new List<string>();

            public bool FailNextLoad { get; set; }

            public bool FailNextUnload { get; set; }

            public bool FailNextResolve { get; set; }

            public Task<Result<ZoneContentLease>> LoadAsync(
                ZoneId zoneId,
                CancellationToken cancellationToken)
            {
                cancellationToken.ThrowIfCancellationRequested();
                Calls.Add("load:" + zoneId.Value);
                if (FailNextLoad)
                {
                    FailNextLoad = false;
                    return Task.FromResult(Result<ZoneContentLease>.Failure("test.load_failed"));
                }

                return Task.FromResult(Result<ZoneContentLease>.Success(
                    new ZoneContentLease("lease:" + zoneId.Value, zoneId)));
            }

            public Task<Result<bool>> UnloadAsync(
                ZoneContentLease lease,
                CancellationToken cancellationToken)
            {
                cancellationToken.ThrowIfCancellationRequested();
                Calls.Add("unload:" + lease.ZoneId.Value);
                if (FailNextUnload)
                {
                    FailNextUnload = false;
                    return Task.FromResult(Result<bool>.Failure("test.unload_failed"));
                }

                return Task.FromResult(Result<bool>.Success(true));
            }

            public Task<Result<ZoneSpawnPointV1>> ResolveAsync(
                ZoneContentLease lease,
                SpawnPointId spawnPointId,
                CancellationToken cancellationToken)
            {
                cancellationToken.ThrowIfCancellationRequested();
                Calls.Add("resolve:" + lease.ZoneId.Value + ":" + spawnPointId.Value);
                if (FailNextResolve)
                {
                    FailNextResolve = false;
                    return Task.FromResult(
                        Result<ZoneSpawnPointV1>.Failure("test.spawn_missing"));
                }

                return Task.FromResult(Result<ZoneSpawnPointV1>.Success(
                    new ZoneSpawnPointV1(spawnPointId, 0, 0, WorldFacingV1.South)));
            }
        }
    }
}

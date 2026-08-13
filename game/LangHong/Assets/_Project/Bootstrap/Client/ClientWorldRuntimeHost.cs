using System;
using System.Threading;
using System.Threading.Tasks;
using LangHong.World.Application;
using LangHong.World.Infrastructure;
using LangHong.World.Presentation;
using UnityEngine;

namespace LangHong.Bootstrap.Client
{
    public sealed class ClientWorldRuntimeHost : MonoBehaviour
    {
        [SerializeField] private ZoneCatalogAsset zoneCatalog;
        [SerializeField] private WorldSimulationProfileSO simulationProfile;
        [SerializeField] private LocalWorldRunner worldRunner;
        [SerializeField] private ZoneTransitionTargetSO initialTarget;

        private CancellationTokenSource lifetimeCancellation;
        private CancellationTokenSource transitionCancellation;
        private ZoneTransitionCoordinator coordinator;

        public event Action<ZoneTransitionResult> TransitionCompleted;

        private void Awake()
        {
            if (zoneCatalog == null || simulationProfile == null || worldRunner == null)
            {
                throw new InvalidOperationException(
                    "ClientWorldRuntimeHost requires zone catalog, simulation profile and world runner.");
            }

            lifetimeCancellation = new CancellationTokenSource();
            var loader = new AddressableZoneContentLoader(
                zoneCatalog,
                new GuidIdentifierGenerator(),
                simulationProfile.PositionQPerWorldUnit);
            coordinator = new ZoneTransitionCoordinator(loader, loader);
        }

        private void Start()
        {
            if (initialTarget != null)
            {
                RequestTransition(initialTarget);
            }
        }

        public void RequestTransition(ZoneTransitionTargetSO target)
        {
            if (target == null)
            {
                throw new ArgumentNullException(nameof(target));
            }

            _ = RequestTransitionAsync(target);
        }

        private async Task RequestTransitionAsync(ZoneTransitionTargetSO target)
        {

            transitionCancellation?.Cancel();
            var requestCancellation = CancellationTokenSource.CreateLinkedTokenSource(
                lifetimeCancellation.Token);
            transitionCancellation = requestCancellation;

            try
            {
                var result = await coordinator
                    .TransitionAsync(target.CreateRequest(), requestCancellation.Token);
                if (result.IsSuccess && result.SpawnPoint.HasValue)
                {
                    worldRunner.PlaceAt(result.SpawnPoint.Value);
                }

                TransitionCompleted?.Invoke(result);
            }
            catch (OperationCanceledException)
            {
                // A newer transition or object lifetime superseded this request.
            }
            catch (Exception exception)
            {
                Debug.LogException(exception, this);
                TransitionCompleted?.Invoke(ZoneTransitionResult.Failure(
                    coordinator.CurrentZoneId,
                    "world.zone.unexpected_error"));
            }
            finally
            {
                requestCancellation.Dispose();
                if (ReferenceEquals(transitionCancellation, requestCancellation))
                {
                    transitionCancellation = null;
                }
            }
        }

        private void OnDestroy()
        {
            transitionCancellation?.Cancel();
            lifetimeCancellation?.Cancel();
            lifetimeCancellation?.Dispose();
        }
    }
}

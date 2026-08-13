using System;
using LangHong.World.Application;
using LangHong.World.Contracts;
using LangHong.World.Domain;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LangHong.World.Presentation
{
    public sealed class LocalWorldRunner : MonoBehaviour
    {
        [SerializeField] private WorldSimulationProfileSO profile;
        [SerializeField] private InputActionReference moveAction;
        [SerializeField] private Transform controlledActor;

        private AdvanceWorldTickHandler tickHandler;
        private WorldSnapshot snapshot;
        private float secondsPerTick;
        private float accumulatedTime;
        private uint inputSequence;
        private bool initialized;
        private Vector2 previousPositionQ;
        private Vector2 currentPositionQ;

        public event Action<WorldStateFrameV1> StateAdvanced;

        public int MinutesPerDay => profile != null ? profile.MinutesPerDay : 0;

        public void PlaceAt(ZoneSpawnPointV1 spawnPoint)
        {
            if (!initialized)
            {
                throw new InvalidOperationException("World runner must initialize before spawn placement.");
            }

            snapshot = new WorldSnapshot(
                snapshot.Tick,
                new WorldActorState(
                    spawnPoint.PositionXQ,
                    spawnPoint.PositionYQ,
                    ToDomain(spawnPoint.Facing)),
                snapshot.Time);
            previousPositionQ = new Vector2(spawnPoint.PositionXQ, spawnPoint.PositionYQ);
            currentPositionQ = previousPositionQ;
            accumulatedTime = 0f;
            ApplyRenderedActorPosition(currentPositionQ);
        }

        private void Awake()
        {
            if (profile == null || moveAction == null || controlledActor == null)
            {
                throw new InvalidOperationException(
                    "LocalWorldRunner requires a simulation profile, Move action and controlled actor.");
            }

            var movementConfig = profile.CreateMovementConfig();
            var timeConfig = profile.CreateTimeConfig();
            var simulation = new WorldSimulation(movementConfig, timeConfig);
            tickHandler = new AdvanceWorldTickHandler(simulation, timeConfig);
            snapshot = profile.CreateInitialSnapshot();
            secondsPerTick = 1f / profile.SimulationTicksPerSecond;
            initialized = true;
            previousPositionQ = new Vector2(snapshot.Actor.PositionXQ, snapshot.Actor.PositionYQ);
            currentPositionQ = previousPositionQ;
            ApplyRenderedActorPosition(currentPositionQ);
        }

        private void OnEnable()
        {
            if (moveAction != null)
            {
                moveAction.action.Enable();
            }
        }

        private void OnDisable()
        {
            if (moveAction != null)
            {
                moveAction.action.Disable();
            }
        }

        private void Update()
        {
            if (!initialized)
            {
                return;
            }

            accumulatedTime += Time.unscaledDeltaTime;
            var ticksThisFrame = 0;
            while (accumulatedTime >= secondsPerTick &&
                   ticksThisFrame < profile.MaximumCatchUpTicksPerFrame)
            {
                AdvanceOneTick();
                accumulatedTime -= secondsPerTick;
                ticksThisFrame++;
            }

            var interpolation = Mathf.Clamp01(accumulatedTime / secondsPerTick);
            ApplyRenderedActorPosition(Vector2.LerpUnclamped(
                previousPositionQ,
                currentPositionQ,
                interpolation));
        }

        private void AdvanceOneTick()
        {
            var move = Vector2.ClampMagnitude(moveAction.action.ReadValue<Vector2>(), 1f);
            var input = new WorldInputFrameV1(
                snapshot.Tick.Value,
                inputSequence++,
                ToInputAxis(move.x),
                ToInputAxis(move.y));
            var result = tickHandler.Handle(snapshot, input);
            snapshot = result.Snapshot;
            previousPositionQ = currentPositionQ;
            currentPositionQ = new Vector2(result.Frame.PositionXQ, result.Frame.PositionYQ);
            StateAdvanced?.Invoke(result.Frame);
        }

        private void ApplyRenderedActorPosition(Vector2 positionQ)
        {
            var current = controlledActor.position;
            var units = profile.PositionQPerWorldUnit;
            controlledActor.position = new Vector3(
                positionQ.x / units,
                positionQ.y / units,
                current.z);
        }

        private static short ToInputAxis(float value)
        {
            var scaled = Mathf.RoundToInt(Mathf.Clamp(value, -1f, 1f) * short.MaxValue);
            return (short)Mathf.Clamp(scaled, -short.MaxValue, short.MaxValue);
        }

        private static CardinalDirection ToDomain(WorldFacingV1 facing)
        {
            switch (facing)
            {
                case WorldFacingV1.South:
                    return CardinalDirection.South;
                case WorldFacingV1.West:
                    return CardinalDirection.West;
                case WorldFacingV1.East:
                    return CardinalDirection.East;
                case WorldFacingV1.North:
                    return CardinalDirection.North;
                default:
                    throw new ArgumentOutOfRangeException(nameof(facing));
            }
        }
    }
}

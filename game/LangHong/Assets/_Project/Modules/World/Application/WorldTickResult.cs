using LangHong.World.Contracts;
using LangHong.World.Domain;

namespace LangHong.World.Application
{
    public readonly struct WorldTickResult
    {
        public WorldTickResult(WorldSnapshot snapshot, WorldStateFrameV1 frame)
        {
            Snapshot = snapshot;
            Frame = frame;
        }

        public WorldSnapshot Snapshot { get; }

        public WorldStateFrameV1 Frame { get; }
    }
}

using System.Threading;
using System.Threading.Tasks;
using LangHong.Foundation.DomainPrimitives;
using LangHong.World.Contracts;

namespace LangHong.World.Application
{
    public interface IZoneSpawnPointResolver
    {
        Task<Result<ZoneSpawnPointV1>> ResolveAsync(
            ZoneContentLease lease,
            SpawnPointId spawnPointId,
            CancellationToken cancellationToken);
    }
}

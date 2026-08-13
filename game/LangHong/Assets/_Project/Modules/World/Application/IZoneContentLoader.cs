using System.Threading;
using System.Threading.Tasks;
using LangHong.Foundation.DomainPrimitives;
using LangHong.World.Contracts;

namespace LangHong.World.Application
{
    public interface IZoneContentLoader
    {
        Task<Result<ZoneContentLease>> LoadAsync(ZoneId zoneId, CancellationToken cancellationToken);

        Task<Result<bool>> UnloadAsync(ZoneContentLease lease, CancellationToken cancellationToken);
    }
}

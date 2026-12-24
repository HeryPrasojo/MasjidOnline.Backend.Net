using System.Threading.Tasks;

namespace MasjidOnline.Data.Interface.IdGenerator;

public interface ISessionIdGenerator
{
    int SessionId { get; }
    int SignedPreKeyId { get; }
    int OneTimePreKeyId { get; }

    Task InitializeAsync(IData data);
}

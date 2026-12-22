using System.Threading.Tasks;
using MasjidOnline.Entity.Chat;

namespace MasjidOnline.Data.Interface.Repository.Chat;

public interface IE2EIdentityKeyRepository
{
    Task<E2EIdentityKey?> GetAsync(int userId);
    Task UpsertAsync(E2EIdentityKey identityKey);
}

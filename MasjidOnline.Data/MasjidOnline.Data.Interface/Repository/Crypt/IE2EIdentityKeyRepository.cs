using System.Threading.Tasks;
using MasjidOnline.Entity.Crypt;

namespace MasjidOnline.Data.Interface.Repository.Crypt;

public interface IE2EIdentityKeyRepository
{
    Task<E2EIdentityKey?> GetAsync(int userId);
    Task UpsertAsync(E2EIdentityKey identityKey);
}

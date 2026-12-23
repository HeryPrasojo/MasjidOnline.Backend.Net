using System.Threading.Tasks;
using MasjidOnline.Entity.Crypt;

namespace MasjidOnline.Data.Interface.Repository.Crypt;

public interface IIdentityKeyRepository
{
    Task<IdentityKey?> GetAsync(int userId);
    Task UpsertAsync(IdentityKey identityKey);
}

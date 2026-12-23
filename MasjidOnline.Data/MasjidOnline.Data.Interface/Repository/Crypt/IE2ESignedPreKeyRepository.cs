using System.Threading.Tasks;
using MasjidOnline.Entity.Crypt;

namespace MasjidOnline.Data.Interface.Repository.Crypt;

public interface IE2ESignedPreKeyRepository
{
    Task<E2ESignedPreKey?> GetLatestAsync(int userId);
    Task UpsertAsync(E2ESignedPreKey signedPreKey);
}

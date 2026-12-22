using System.Threading.Tasks;
using MasjidOnline.Entity.Chat;

namespace MasjidOnline.Data.Interface.Repository.Chat;

public interface IE2ESignedPreKeyRepository
{
    Task<E2ESignedPreKey?> GetLatestAsync(int userId);
    Task UpsertAsync(E2ESignedPreKey signedPreKey);
}

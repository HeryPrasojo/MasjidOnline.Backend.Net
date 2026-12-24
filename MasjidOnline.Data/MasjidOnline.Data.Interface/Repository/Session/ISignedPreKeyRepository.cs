using System.Threading.Tasks;
using MasjidOnline.Entity.Session;

namespace MasjidOnline.Data.Interface.Repository.Session;

public interface ISignedPreKeyRepository
{
    Task AddAsync(SignedPreKey signedPreKey);
    Task<bool> AnyAsync(int sessionId, int clientKeyId);
    Task<SignedPreKey?> FirstOrDefaultAsync(int userId);
    Task<int> GetMaxIdAsync();
}

using System.Collections.Generic;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.ViewModel.Session.SignedPreKey;
using MasjidOnline.Entity.Session;

namespace MasjidOnline.Data.Interface.Repository.Session;

public interface ISignedPreKeyRepository
{
    Task AddAsync(SignedPreKey signedPreKey);
    Task<bool> AnyAsync(int sessionId, int clientKeyId);
    Task<SignedPreKey?> FirstOrDefaultAsync(int userId);
    Task<IEnumerable<ForGetPublicKey>> GetForGetPublicKeyAsync(IEnumerable<int> sessionIds);
    Task<IEnumerable<int>> GetIdsAsync(int sessionId);
    Task<int> GetMaxIdAsync();
    void Remove(IEnumerable<int> ids);
}

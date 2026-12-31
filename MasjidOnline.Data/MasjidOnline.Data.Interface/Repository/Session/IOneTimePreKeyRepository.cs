using System.Collections.Generic;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.ViewModel.Session.OneTimePreKey;
using MasjidOnline.Entity.Session;

namespace MasjidOnline.Data.Interface.Repository.Session;

public interface IOneTimePreKeyRepository
{
    Task AddAsync(IEnumerable<OneTimePreKey> preKeys);
    Task<IEnumerable<ForGetPublicKey>> GetForGetPublicKeyAsync(IEnumerable<int> sessionIds);
    Task<IEnumerable<int>> GetIdsAsync(int sessionId);
    Task<int> GetMaxIdAsync();
    void Remove(IEnumerable<int> ids);
}

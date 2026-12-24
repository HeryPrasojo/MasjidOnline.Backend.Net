using System.Collections.Generic;
using System.Threading.Tasks;
using MasjidOnline.Entity.Session;

namespace MasjidOnline.Data.Interface.Repository.Session;

public interface IOneTimePreKeyRepository
{
    Task AddAsync(IEnumerable<OneTimePreKey> preKeys);
    Task<int> GetMaxIdAsync();
}

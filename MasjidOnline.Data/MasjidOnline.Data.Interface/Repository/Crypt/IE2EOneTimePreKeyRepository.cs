using System.Collections.Generic;
using System.Threading.Tasks;
using MasjidOnline.Entity.Crypt;

namespace MasjidOnline.Data.Interface.Repository.Crypt;

public interface IE2EOneTimePreKeyRepository
{
    Task AddAsync(IEnumerable<E2EOneTimePreKey> preKeys);
    Task<E2EOneTimePreKey?> TakeAsync(int userId);
}

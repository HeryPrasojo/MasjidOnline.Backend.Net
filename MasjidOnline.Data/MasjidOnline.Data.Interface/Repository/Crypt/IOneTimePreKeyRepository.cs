using System.Collections.Generic;
using System.Threading.Tasks;
using MasjidOnline.Entity.Crypt;

namespace MasjidOnline.Data.Interface.Repository.Crypt;

public interface IOneTimePreKeyRepository
{
    Task AddAsync(IEnumerable<OneTimePreKey> preKeys);
    Task<OneTimePreKey?> TakeAsync(int userId);
}

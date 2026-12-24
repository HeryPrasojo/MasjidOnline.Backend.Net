using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Session;
using MasjidOnline.Entity.Session;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Session;

public class OneTimePreKeyRepository(DbContext _dbContext) : IOneTimePreKeyRepository
{
    private readonly DbSet<OneTimePreKey> _dbSet = _dbContext.Set<OneTimePreKey>();

    public async Task AddAsync(IEnumerable<OneTimePreKey> preKeys)
    {
        await _dbSet.AddRangeAsync(preKeys);
    }

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }
}

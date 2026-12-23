using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Crypt;
using MasjidOnline.Entity.Crypt;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Crypt;

public class E2EOneTimePreKeyRepository(DbContext _dbContext) : IE2EOneTimePreKeyRepository
{
    private readonly DbSet<E2EOneTimePreKey> _dbSet = _dbContext.Set<E2EOneTimePreKey>();

    public async Task AddAsync(IEnumerable<E2EOneTimePreKey> preKeys)
    {
        await _dbSet.AddRangeAsync(preKeys);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<E2EOneTimePreKey?> TakeAsync(int userId)
    {
        var preKey = await _dbSet.FirstOrDefaultAsync(e => e.UserId == userId);

        if (preKey == null)
            return null;

        _dbSet.Remove(preKey);
        await _dbContext.SaveChangesAsync();

        return preKey;
    }
}

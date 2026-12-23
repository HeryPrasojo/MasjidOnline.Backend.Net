using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Crypt;
using MasjidOnline.Entity.Crypt;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Crypt;

public class OneTimePreKeyRepository(DbContext _dbContext) : IOneTimePreKeyRepository
{
    private readonly DbSet<OneTimePreKey> _dbSet = _dbContext.Set<OneTimePreKey>();

    public async Task AddAsync(IEnumerable<OneTimePreKey> preKeys)
    {
        await _dbSet.AddRangeAsync(preKeys);
        await _dbContext.SaveChangesAsync();
    }

    public async Task<OneTimePreKey?> TakeAsync(int userId)
    {
        var preKey = await _dbSet.FirstOrDefaultAsync(e => e.UserId == userId);

        if (preKey == null)
            return null;

        _dbSet.Remove(preKey);
        await _dbContext.SaveChangesAsync();

        return preKey;
    }
}

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Session;
using MasjidOnline.Data.Interface.ViewModel.Session.OneTimePreKey;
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

    public async Task<IEnumerable<int>> GetIdsAsync(int sessionId)
    {
        return await _dbSet.Where(e => e.SessionId == sessionId)
            .Select(e => e.Id)
            .ToArrayAsync();
    }

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }


    public async Task<IEnumerable<ForGetPublicKey>> GetForGetPublicKeyAsync(IEnumerable<int> sessionIds)
    {
        return await _dbSet
            .Where(e => sessionIds.Contains(e.SessionId))
            .GroupBy(e => e.SessionId)
            .Select(g => g
                .OrderBy(e => e.ClientKeyId)
                .Select(e => new ForGetPublicKey
                {
                    ClientKeyId = e.ClientKeyId,
                    Id = e.Id,
                    PublicKey = e.PublicKey,
                    SessionId = e.SessionId,
                })
                .First())
            .ToArrayAsync();
    }

    public void Remove(IEnumerable<int> ids)
    {
        var oneTimePreKeys = ids.Select(id => new OneTimePreKey
        {
            Id = id,
        });

        _dbSet.RemoveRange(oneTimePreKeys);
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Session;
using MasjidOnline.Data.Interface.ViewModel.Session.SignedPreKey;
using MasjidOnline.Entity.Session;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Session;

public class SignedPreKeyRepository(DbContext _dbContext) : ISignedPreKeyRepository
{
    private readonly DbSet<SignedPreKey> _dbSet = _dbContext.Set<SignedPreKey>();

    public async Task AddAsync(SignedPreKey signedPreKey)
    {
        await _dbSet.AddAsync(signedPreKey);
    }

    public async Task<bool> AnyAsync(int sessionId, int clientKeyId)
    {
        return await _dbSet.AnyAsync(e => (e.SessionId == sessionId) && (e.ClientKeyId == clientKeyId));
    }

    public async Task<SignedPreKey?> FirstOrDefaultAsync(int sessionId)
    {
        return await _dbSet.Where(e => e.SessionId == sessionId).OrderByDescending(e => e.Id).FirstOrDefaultAsync();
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

    public async Task<int> GetMaxClientKeyIdAsync(int sessionId)
    {
        return await _dbSet.Where(e => e.SessionId == sessionId)
            .MaxAsync(e => (int?)e.ClientKeyId) ?? 0;
    }


    public async Task<IEnumerable<ForGetPublicKey>> GetForGetPublicKeyAsync(IEnumerable<int> sessionIds)
    {
        return await _dbSet
            .Where(e => sessionIds.Contains(e.SessionId))
            .GroupBy(e => e.SessionId)
            .Select(g => g
                .OrderByDescending(e => e.ClientKeyId)
                .Select(e => new ForGetPublicKey
                {
                    ClientKeyId = e.ClientKeyId,
                    PublicKey = e.PublicKey,
                    SessionId = e.SessionId,
                    Signature = e.Signature,
                })
                .First())
            .ToArrayAsync();
    }

    public void Remove(IEnumerable<int> ids)
    {
        var oneTimePreKeys = ids.Select(id => new SignedPreKey
        {
            Id = id,
        });

        _dbSet.RemoveRange(oneTimePreKeys);
    }
}

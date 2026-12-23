using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Crypt;
using MasjidOnline.Entity.Crypt;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Crypt;

public class E2EIdentityKeyRepository(DbContext _dbContext) : IE2EIdentityKeyRepository
{
    private readonly DbSet<E2EIdentityKey> _dbSet = _dbContext.Set<E2EIdentityKey>();

    public async Task<E2EIdentityKey?> GetAsync(int userId)
    {
        return await _dbSet.FirstOrDefaultAsync(e => e.UserId == userId);
    }

    public async Task UpsertAsync(E2EIdentityKey identityKey)
    {
        var existing = await _dbSet.FirstOrDefaultAsync(e => e.UserId == identityKey.UserId);

        if (existing == null)
        {
            await _dbSet.AddAsync(identityKey);
        }
        else
        {
            existing.X25519PublicKey = identityKey.X25519PublicKey;
            existing.Ed25519PublicKey = identityKey.Ed25519PublicKey;
        }

        await _dbContext.SaveChangesAsync();
    }
}

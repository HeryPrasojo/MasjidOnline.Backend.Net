using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Crypt;
using MasjidOnline.Entity.Crypt;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Crypt;

public class IdentityKeyRepository(DbContext _dbContext) : IIdentityKeyRepository
{
    private readonly DbSet<IdentityKey> _dbSet = _dbContext.Set<IdentityKey>();

    public async Task<IdentityKey?> GetAsync(int userId)
    {
        return await _dbSet.FirstOrDefaultAsync(e => e.UserId == userId);
    }

    public async Task UpsertAsync(IdentityKey identityKey)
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

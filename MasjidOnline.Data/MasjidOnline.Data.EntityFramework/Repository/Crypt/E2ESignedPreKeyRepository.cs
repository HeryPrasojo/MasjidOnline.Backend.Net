using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Crypt;
using MasjidOnline.Entity.Crypt;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Crypt;

public class E2ESignedPreKeyRepository(DbContext _dbContext) : IE2ESignedPreKeyRepository
{
    private readonly DbSet<E2ESignedPreKey> _dbSet = _dbContext.Set<E2ESignedPreKey>();

    public async Task<E2ESignedPreKey?> GetLatestAsync(int userId)
    {
        return await _dbSet.Where(e => e.UserId == userId).OrderByDescending(e => e.Id).FirstOrDefaultAsync();
    }

    public async Task UpsertAsync(E2ESignedPreKey signedPreKey)
    {
        var existing = await _dbSet.FirstOrDefaultAsync(e => e.UserId == signedPreKey.UserId && e.Id == signedPreKey.Id);

        if (existing == null)
        {
            await _dbSet.AddAsync(signedPreKey);
        }
        else
        {
            existing.PublicKey = signedPreKey.PublicKey;
            existing.Signature = signedPreKey.Signature;
        }

        await _dbContext.SaveChangesAsync();
    }
}

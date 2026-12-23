using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Crypt;
using MasjidOnline.Entity.Crypt;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Crypt;

public class SignedPreKeyRepository(DbContext _dbContext) : ISignedPreKeyRepository
{
    private readonly DbSet<SignedPreKey> _dbSet = _dbContext.Set<SignedPreKey>();

    public async Task<SignedPreKey?> GetLatestAsync(int userId)
    {
        return await _dbSet.Where(e => e.UserId == userId).OrderByDescending(e => e.Id).FirstOrDefaultAsync();
    }

    public async Task UpsertAsync(SignedPreKey signedPreKey)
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

using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Session;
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

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }
}

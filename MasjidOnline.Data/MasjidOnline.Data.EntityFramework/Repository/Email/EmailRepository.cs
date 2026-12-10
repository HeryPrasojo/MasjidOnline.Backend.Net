using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Email;
using MasjidOnline.Entity.Email;
using Microsoft.EntityFrameworkCore;
using EmailEntity = MasjidOnline.Entity.Email.Email;

namespace MasjidOnline.Data.EntityFramework.Repository.Email;

public class EmailRepository(DbContext _dbContext) : IEmailRepository
{
    private readonly DbSet<EmailEntity> _dbSet = _dbContext.Set<EmailEntity>();

    public async Task AddAsync(EmailEntity email)
    {
        await _dbSet.AddAsync(email);
    }

    public async Task<bool> AnyAsync(string address)
    {
        return await _dbSet.AnyAsync(e => e.Address == address);
    }

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }
}

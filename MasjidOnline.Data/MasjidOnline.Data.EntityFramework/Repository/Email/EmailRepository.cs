using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Email;
using MasjidOnline.Data.Interface.ViewModel.Email;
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

    public async Task<int> GetIdAsync(string address)
    {
        return await _dbSet.Where(e => e.Address == address)
            .Select(e => e.Id)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<ForInternalUserView>> GetForUserInternalViewAsync(IEnumerable<int> ids)
    {
        return await _dbSet.Where(e => ids.Contains(e.Id))
            .Select(e => new ForInternalUserView
            {
                Address = e.Address,
                Id = e.Id,
            })
            .ToArrayAsync();
    }

    public async Task<string?> GetAddressAsync(int id)
    {
        return await _dbSet.Where(e => e.Id == id)
            .Select(e => e.Address)
            .FirstOrDefaultAsync();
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

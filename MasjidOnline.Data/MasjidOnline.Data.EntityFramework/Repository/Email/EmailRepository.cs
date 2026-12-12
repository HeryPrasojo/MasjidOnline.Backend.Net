using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Email;
using MasjidOnline.Data.Interface.ViewModel.Email;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Email;

public class EmailRepository(DbContext _dbContext) : IEmailRepository
{
    private readonly DbSet<Entity.Email.Email> _dbSet = _dbContext.Set<Entity.Email.Email>();

    public async Task AddAsync(Entity.Email.Email email)
    {
        await _dbSet.AddAsync(email);
    }

    public async Task<int> GetIdAsync(string address)
    {
        return await _dbSet.Where(e => e.Address == address)
            .Select(e => e.Id)
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<ForContactListView>> GetForContactListViewAsync(IEnumerable<int> ids)
    {
        return await _dbSet.Where(e => ids.Contains(e.Id))
            .Select(e => new ForContactListView
            {
                Address = e.Address,
                Id = e.Id,
            })
            .ToArrayAsync();
    }

    public async Task<IEnumerable<ForUserInternalView>> GetForUserInternalViewAsync(IEnumerable<int> ids)
    {
        return await _dbSet.Where(e => ids.Contains(e.Id))
            .Select(e => new ForUserInternalView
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

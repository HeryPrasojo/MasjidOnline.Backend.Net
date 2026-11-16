using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.ContactList;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.ContactList;

public class ContactListRepository(DbContext _dbContext) : IContactListRepository
{
    private readonly DbSet<Entity.ContactList.ContactList> _dbSet = _dbContext.Set<Entity.ContactList.ContactList>();

    public async Task AddAsync(Entity.ContactList.ContactList contactList)
    {
        await _dbSet.AddAsync(contactList);
    }

    public async Task<bool> AnyAsync(int userId, int contactUserId)
    {
        return await _dbSet.AnyAsync(e => (e.UserId == userId) && (e.ContactUserId == contactUserId));
    }

    public async Task<Entity.ContactList.ContactList?> FirstOrDefaultAsync(int userId, int contactUserId)
    {
        return await _dbSet.FirstOrDefaultAsync(e => (e.UserId == userId) && (e.ContactUserId == contactUserId));
    }

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }
}

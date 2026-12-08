using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.ContactList;
using MasjidOnline.Data.Interface.ViewModel.ContactList;
using MasjidOnline.Data.Interface.ViewModel.Repository;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.ContactList;

public class ContactListRepository(DbContext _dbContext) : IContactListRepository
{
    private readonly DbSet<Entity.ContactList.ContactList> _dbSet = _dbContext.Set<Entity.ContactList.ContactList>();

    public async Task AddAsync(Entity.ContactList.ContactList contactList)
    {
        await _dbSet.AddAsync(contactList);
    }

    public async Task DeleteAsync(int userId, int id)
    {
        var contactList = new Entity.ContactList.ContactList
        {
            Id = id,
            UserId = userId,
        };

        _dbSet.Attach(contactList);

        _dbSet.Remove(contactList);
    }

    public async Task<TableResult<TableRecord>> GetTableAsync(int userId, int skip = 0, int take = 1)
    {
        var queryable = _dbSet.Where(e => e.UserId == userId).OrderBy(e => e.Id);
        var count = await queryable.LongCountAsync();

        return new()
        {
            Records = await queryable.Skip(skip)
                .Take(take)
                .Select(e => new TableRecord
                {
                    Id = e.Id,
                    Name = e.Name,
                })
                .ToArrayAsync(),
            RecordCount = count,
        };
    }

    public async Task<bool> AnyAsync(int userId, int contactUserId)
    {
        return await _dbSet.AnyAsync(e => (e.UserId == userId) && (e.ContactUserId == contactUserId));
    }

    public async Task<Entity.ContactList.ContactList?> FirstOrDefaultAsync(int userId, int contactUserId)
    {
        return await _dbSet.FirstOrDefaultAsync(e => (e.UserId == userId) && (e.ContactUserId == contactUserId));
    }

    public async Task<ForDelete?> GetForDeleteAsync(int userId, int id)
    {
        return await _dbSet.Where(e => (e.UserId == userId) && (e.Id == id))
            .Select(e => new ForDelete
            {
                ContactUserId = e.ContactUserId,
                Name = e.Name,
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ForSave?> GetForSaveAsync(int userId, int id)
    {
        return await _dbSet.Where(e => (e.UserId == userId) && (e.Id == id))
            .Select(e => new ForSave
            {
                Name = e.Name,
            })
            .FirstOrDefaultAsync();
    }

    public void Update(Entity.ContactList.ContactList contactList)
    {
        var entityEntry = _dbSet.Attach(contactList);

        entityEntry.Property(e => e.Name).IsModified = true;
    }

    public async Task<View?> GetViewAsync(int userId, int id)
    {
        return await _dbSet.Where(e => (e.UserId == userId) && (e.Id == id))
            .Select(e => new View
            {
                ContactUserId = e.ContactUserId,
                Id = e.Id,
                Name = e.Name,
            })
            .FirstOrDefaultAsync();
    }

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }
}

using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.ContactList;
using MasjidOnline.Data.Interface.ViewModel.ContactListEmail;
using MasjidOnline.Entity.ContactList;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.ContactList;

public class ContactListEmailRepository(DbContext _dbContext) : IContactListEmailRepository
{
    private readonly DbSet<ContactListEmail> _dbSet = _dbContext.Set<ContactListEmail>();

    public async Task AddAsync(ContactListEmail contactListEmail)
    {
        await _dbSet.AddAsync(contactListEmail);
    }

    public void Update(ContactListEmail contactListEmail)
    {
        _dbSet.Attach(contactListEmail)
            .Property(e => e.EmailId)
            .IsModified = true;
    }

    public async Task<bool> AnyAsync(IEnumerable<int> contactListIds, int emailId)
    {
        return await _dbSet.AnyAsync(e => contactListIds.Contains(e.ContactListId) && (e.EmailId == emailId));
    }

    public async Task DeleteAsync(int contactListId)
    {
        var contactListEmailIds = await _dbSet.Where(e => e.ContactListId == contactListId)
            .Select(e => e.Id)
            .ToArrayAsync();

        var contactListEmails = contactListEmailIds.Select(contactListEmailId => new ContactListEmail
        {
            Id = contactListEmailId,
        });

        _dbSet.RemoveRange(contactListEmails);
    }

    public void Delete(int id)
    {
        _dbSet.Remove(new ContactListEmail { Id = id });
    }

    public async Task<IEnumerable<View>> GetViewsAsync(int contactListId)
    {
        return await _dbSet.Where(e => e.ContactListId == contactListId)
            .Select(e => new View
            {
                ContactListId = e.ContactListId,
                EmailId = e.EmailId,
                Id = e.Id,
            })
            .ToArrayAsync();
    }

    public async Task<View?> GetViewAsync(int id)
    {
        return await _dbSet.Where(e => e.Id == id)
            .Select(e => new View
            {
                ContactListId = e.ContactListId,
                EmailId = e.EmailId,
                Id = e.Id,
            })
            .FirstOrDefaultAsync();
    }

    public async Task<IEnumerable<int>> GetIdsByContactListIdAsync(int contactListId)
    {
        return await _dbSet.Where(e => e.ContactListId == contactListId)
            .Select(e => e.Id)
            .ToArrayAsync();
    }

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }
}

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

    public async Task<IEnumerable<ForDelete>> GetForDeleteAsync(int contactListId)
    {
        return await _dbSet.Where(e => e.ContactListId == contactListId)
            .Select(e => new ForDelete
            {
                Email = e.Email,
                Id = e.Id,
            })
            .ToArrayAsync();
    }

    public async Task<IEnumerable<View>> GetEmailsAsync(int contactListId)
    {
        return await _dbSet.Where(e => e.ContactListId == contactListId)
            .Select(e => new View
            {
                ContactListId = e.ContactListId,
                Email = e.Email,
                Id = e.Id,
            })
            .ToArrayAsync();
    }
}

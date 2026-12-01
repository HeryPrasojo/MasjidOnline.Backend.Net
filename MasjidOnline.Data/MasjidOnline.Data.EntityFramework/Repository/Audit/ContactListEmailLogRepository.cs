using System;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Audit;
using MasjidOnline.Entity.Audit;
using MasjidOnline.Entity.ContactList;
using Microsoft.EntityFrameworkCore;

namespace MasjidOnline.Data.EntityFramework.Repository.Audit;

public class ContactListEmailLogRepository(DbContext _dbContext) : IContactListEmailLogRepository
{
    private readonly DbSet<ContactListEmailLog> _dbSet = _dbContext.Set<ContactListEmailLog>();

    public async Task AddAddAsync(int id, DateTime dateTime, int logUserId, ContactListEmail contactListEmail)
    {
        var contactListEmailLog = new ContactListEmailLog
        {
            Id = id,
            LogDateTime = dateTime,
            LogType = ContactListEmailLogType.Add,
            LogUserId = logUserId,

            ContactListEmailId = contactListEmail.Id,
            ContactListId = contactListEmail.ContactListId,
            Email = contactListEmail.Email,
        };

        await _dbSet.AddAsync(contactListEmailLog);
    }

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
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
            EmailId = contactListEmail.EmailId,
        };

        await _dbSet.AddAsync(contactListEmailLog);
    }

    public async Task AddSaveAsync(int id, DateTime dateTime, int logUserId, ContactListEmail contactListEmail)
    {
        var contactListEmailLog = new ContactListEmailLog
        {
            Id = id,
            LogDateTime = dateTime,
            LogType = ContactListEmailLogType.Save,
            LogUserId = logUserId,

            ContactListEmailId = contactListEmail.Id,
            ContactListId = contactListEmail.ContactListId,
            EmailId = contactListEmail.EmailId,
        };

        await _dbSet.AddAsync(contactListEmailLog);
    }

    public async Task AddDeleteAsync(IEnumerable<int> ids, DateTime dateTime, int logUserId, IEnumerable<int> contactListEmailIds)
    {
        var contactListEmailLogs = ids.Zip(contactListEmailIds, (id, contactListEmailId) => new ContactListEmailLog
        {
            Id = id,
            LogDateTime = dateTime,
            LogType = ContactListEmailLogType.Delete,
            LogUserId = logUserId,

            ContactListEmailId = contactListEmailId,
        });

        await _dbSet.AddRangeAsync(contactListEmailLogs);
    }

    public async Task AddDeleteAsync(int id, DateTime dateTime, int logUserId, int contactListEmailId)
    {
        var contactListEmailLog = new ContactListEmailLog
        {
            Id = id,
            LogDateTime = dateTime,
            LogType = ContactListEmailLogType.Delete,
            LogUserId = logUserId,

            ContactListEmailId = contactListEmailId,
        };

        await _dbSet.AddAsync(contactListEmailLog);
    }

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }
}

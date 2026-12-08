using System;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.Repository.Audit;
using MasjidOnline.Entity.Audit;
using Microsoft.EntityFrameworkCore;
using ContactListEntity = MasjidOnline.Entity.ContactList.ContactList;

namespace MasjidOnline.Data.EntityFramework.Repository.Audit;

public class ContactListLogRepository(DbContext _dbContext) : IContactListLogRepository
{
    private readonly DbSet<ContactListLog> _dbSet = _dbContext.Set<ContactListLog>();

    public async Task AddAddAsync(int id, DateTime dateTime, int logUserId, ContactListEntity contactList)
    {
        var contactListLog = new ContactListLog
        {
            Id = id,
            LogDateTime = dateTime,
            LogType = ContactListLogType.Add,
            LogUserId = logUserId,

            ContactListId = contactList.Id,
            ContactUserId = contactList.ContactUserId,
            Name = contactList.Name,
            UserId = contactList.UserId,
        };

        await _dbSet.AddAsync(contactListLog);
    }

    public async Task AddSaveAsync(int id, DateTime dateTime, int logUserId, ContactListEntity contactList)
    {
        var contactListLog = new ContactListLog
        {
            Id = id,
            LogDateTime = dateTime,
            LogType = ContactListLogType.Save,
            LogUserId = logUserId,

            ContactListId = contactList.Id,
            ContactUserId = contactList.ContactUserId,
            Name = contactList.Name,
            UserId = contactList.UserId,
        };

        await _dbSet.AddAsync(contactListLog);
    }

    public async Task AddDeleteAsync(int id, DateTime dateTime, int logUserId, ContactListEntity contactList)
    {
        var contactListLog = new ContactListLog
        {
            Id = id,
            LogDateTime = dateTime,
            LogType = ContactListLogType.Delete,
            LogUserId = logUserId,

            ContactListId = contactList.Id,
            ContactUserId = contactList.ContactUserId,
            Name = contactList.Name,
            UserId = contactList.UserId,
        };

        await _dbSet.AddAsync(contactListLog);
    }

    public async Task<int> GetMaxIdAsync()
    {
        return await _dbSet.MaxAsync(e => (int?)e.Id) ?? 0;
    }
}

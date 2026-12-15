using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MasjidOnline.Entity.ContactList;

namespace MasjidOnline.Data.Interface.Repository.Audit;

public interface IContactListEmailLogRepository
{
    Task AddAddAsync(int id, DateTime dateTime, int logUserId, ContactListEmail contactListEmail);
    Task AddSaveAsync(int id, DateTime dateTime, int logUserId, ContactListEmail contactListEmail);
    Task AddDeleteAsync(IEnumerable<int> ids, DateTime dateTime, int logUserId, IEnumerable<int> contactListEmailIds);
    Task AddDeleteAsync(int id, DateTime dateTime, int logUserId, int contactListEmailId);
    Task<int> GetMaxIdAsync();
}

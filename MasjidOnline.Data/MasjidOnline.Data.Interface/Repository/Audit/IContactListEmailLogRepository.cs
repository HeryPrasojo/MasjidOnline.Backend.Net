using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MasjidOnline.Entity.ContactList;

namespace MasjidOnline.Data.Interface.Repository.Audit;

public interface IContactListEmailLogRepository
{
    Task AddAddAsync(int id, DateTime dateTime, int logUserId, ContactListEmail contactListEmail);
    Task AddDeleteAsync(IEnumerable<int> ids, DateTime dateTime, int logUserId, IEnumerable<ContactListEmail> contactListEmails);
    Task<int> GetMaxIdAsync();
}

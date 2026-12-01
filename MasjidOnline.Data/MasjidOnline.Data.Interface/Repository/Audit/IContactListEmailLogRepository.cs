using System;
using System.Threading.Tasks;
using MasjidOnline.Entity.ContactList;

namespace MasjidOnline.Data.Interface.Repository.Audit;

public interface IContactListEmailLogRepository
{
    Task AddAddAsync(int id, DateTime dateTime, int logUserId, ContactListEmail contactListEmail);
    Task<int> GetMaxIdAsync();
}

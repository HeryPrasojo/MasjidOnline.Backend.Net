using System;
using System.Threading.Tasks;
using MasjidOnline.Entity.ContactList;
using ContactListEntity = MasjidOnline.Entity.ContactList.ContactList;

namespace MasjidOnline.Data.Interface.Repository.Audit;

public interface IContactListLogRepository
{
    Task AddAddAsync(int id, DateTime dateTime, int logUserId, ContactListEntity contactList);
    Task AddDeleteAsync(int id, DateTime dateTime, int logUserId, ContactListEntity contactList);
    Task<int> GetMaxIdAsync();
}

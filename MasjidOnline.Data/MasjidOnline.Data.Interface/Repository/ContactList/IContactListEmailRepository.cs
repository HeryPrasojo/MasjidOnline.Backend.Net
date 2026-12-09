using System.Collections.Generic;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.ViewModel.ContactListEmail;
using MasjidOnline.Entity.ContactList;

namespace MasjidOnline.Data.Interface.Repository.ContactList;

public interface IContactListEmailRepository
{
    Task AddAsync(ContactListEmail contactListEmail);
    Task<bool> AnyAsync(IEnumerable<int> contactListIds, string email);
    Task DeleteAsync(int contactListId);
    Task<IEnumerable<View>> GetEmailsAsync(int contactListId);
    Task<IEnumerable<int>> GetIdsByContactListIdAsync(int contactListId);
}

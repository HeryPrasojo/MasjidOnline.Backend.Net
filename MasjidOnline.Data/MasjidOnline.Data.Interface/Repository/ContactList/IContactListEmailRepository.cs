using System.Collections.Generic;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.ViewModel.ContactListEmail;
using MasjidOnline.Entity.ContactList;

namespace MasjidOnline.Data.Interface.Repository.ContactList;

public interface IContactListEmailRepository
{
    Task AddAsync(ContactListEmail contactListEmail);
    void Update(ContactListEmail contactListEmail);
    Task<bool> AnyAsync(IEnumerable<int> contactListIds, int emailId);
    Task DeleteAsync(IEnumerable<int> ids);
    void Delete(int id);
    Task<IEnumerable<View>> GetViewsAsync(int contactListId);
    Task<View?> GetViewAsync(int id);
    Task<IEnumerable<int>> GetIdsByContactListIdAsync(int contactListId);
    Task<int> GetMaxIdAsync();
}

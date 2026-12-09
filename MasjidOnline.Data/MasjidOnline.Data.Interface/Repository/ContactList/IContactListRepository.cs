using System.Collections.Generic;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.ViewModel.ContactList;
using MasjidOnline.Data.Interface.ViewModel.Repository;
using ContactListEntity = MasjidOnline.Entity.ContactList.ContactList;

namespace MasjidOnline.Data.Interface.Repository.ContactList;

public interface IContactListRepository
{
    Task AddAsync(ContactListEntity contactList);
    Task DeleteAsync(int userId, int id);
    Task<ForSave?> GetForSaveAsync(int userId, int id);
    void Update(ContactListEntity contactList);
    Task<View?> GetViewAsync(int userId, int id);
    Task<TableResult<TableRecord>> GetTableAsync(int userId, int skip = 0, int take = 1);
    Task<int> GetMaxIdAsync();
    Task<IEnumerable<int>> GetIdsByUserIdAsync(int userId);
    Task<bool> AnyForDeleteAsync(int userId, int id);
}

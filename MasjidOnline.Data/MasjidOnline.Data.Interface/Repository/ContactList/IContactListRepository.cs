using System.Collections.Generic;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.ViewModel.ContactList;
using MasjidOnline.Data.Interface.ViewModel.Repository;
using ContactListEntity = MasjidOnline.Entity.ContactList.ContactList;

namespace MasjidOnline.Data.Interface.Repository.ContactList;

public interface IContactListRepository
{
    Task AddAsync(ContactListEntity contactList);
    Task DeleteAsync(int id, int userId);
    Task<ForSave?> GetForSaveAsync(int id, int userId);
    void Update(ContactListEntity contactList);
    Task<View?> GetViewAsync(int id, int userId);
    Task<TableResult<TableRecord>> GetTableAsync(int userId, int skip = 0, int take = 1);
    Task<int> GetMaxIdAsync();
    Task<IEnumerable<int>> GetIdsByUserIdAsync(int userId);
    Task<bool> AnyAsync(int id, int userId);
}

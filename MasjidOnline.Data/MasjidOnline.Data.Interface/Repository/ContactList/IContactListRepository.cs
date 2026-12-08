using System.Threading.Tasks;
using MasjidOnline.Data.Interface.ViewModel.ContactList;
using MasjidOnline.Data.Interface.ViewModel.Repository;
using MasjidOnline.Entity.ContactList;
using ContactListEntity = MasjidOnline.Entity.ContactList.ContactList;

namespace MasjidOnline.Data.Interface.Repository.ContactList;

public interface IContactListRepository
{
    Task AddAsync(ContactListEntity contactList);
    Task<bool> AnyAsync(int userId, int contactUserId);
    Task<ContactListEntity?> FirstOrDefaultAsync(int userId, int contactUserId);
    Task DeleteAsync(int userId, int id);
    Task<ForDelete?> GetForDeleteAsync(int userId, int id);
    Task<ForSave?> GetForSaveAsync(int userId, int id);
    void Update(ContactListEntity contactList);
    Task<View?> GetViewAsync(int userId, int id);
    Task<TableResult<TableRecord>> GetTableAsync(int userId, int skip = 0, int take = 1);
    Task<int> GetMaxIdAsync();
}

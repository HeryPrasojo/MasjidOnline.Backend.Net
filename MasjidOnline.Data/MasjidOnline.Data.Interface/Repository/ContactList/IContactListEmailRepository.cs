using System.Collections.Generic;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.ViewModel.ContactListEmail;
using MasjidOnline.Entity.ContactList;

namespace MasjidOnline.Data.Interface.Repository.ContactList;

public interface IContactListEmailRepository
{
    Task AddAsync(ContactListEmail contactListEmail);
    Task DeleteAsync(int contactListId);
    Task<IEnumerable<View>> GetEmailsAsync(int contactListId);
    Task<IEnumerable<ForDelete>> GetForDeleteAsync(int contactListId);
}

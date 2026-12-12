using System.Collections.Generic;
using System.Threading.Tasks;
using MasjidOnline.Data.Interface.ViewModel.Email;
using EmailEntity = MasjidOnline.Entity.Email.Email;

namespace MasjidOnline.Data.Interface.Repository.Email;

public interface IEmailRepository
{
    Task AddAsync(EmailEntity email);
    Task<bool> AnyAsync(string address);
    Task<int> GetIdAsync(string address);
    Task<IEnumerable<ForUserInternalView>> GetForUserInternalViewAsync(IEnumerable<int> ids);
    Task<string?> GetAddressAsync(int id);
    Task<int> GetMaxIdAsync();
    Task<IEnumerable<ForContactListView>> GetForContactListViewAsync(IEnumerable<int> ids);
}

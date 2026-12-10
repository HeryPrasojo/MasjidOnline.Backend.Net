using System.Threading.Tasks;
using MasjidOnline.Entity.Email;
using EmailEntity = MasjidOnline.Entity.Email.Email;

namespace MasjidOnline.Data.Interface.Repository.Email;

public interface IEmailRepository
{
    Task AddAsync(EmailEntity email);
    Task<bool> AnyAsync(string address);
    Task<int> GetMaxIdAsync();
}

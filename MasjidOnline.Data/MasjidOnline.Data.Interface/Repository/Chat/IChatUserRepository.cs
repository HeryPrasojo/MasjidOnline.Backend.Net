using System.Threading.Tasks;
using MasjidOnline.Entity.Chat;

namespace MasjidOnline.Data.Interface.Repository.Chat;

public interface IChatUserRepository
{
    Task AddAsync(ChatUser chatUser);
    Task<int> GetMaxIdAsync();
}
